// File:     src/client-app/ClientCareerCoordinator.cs
// Created:  2026-11-03
// Modified: 2026-12-31 (PR #607 review: delete only the confirmed save)
// Modified (prior): 2026-12-31
// Modified (prior): 2026-12-21
// Modified (prior): 2026-11-18
// Author:   —
// Spec:     docs/tracking/interactive-unity-client-design.md §5-P7 (P7b), §5-P8,
//           UI / Client Framework #38 FR-UI-002/006/009/012, Code Standards #20 §12 rule 1
// Purpose:  Serialize career operations off the UI thread; publish immutable cached screen views and
//           apply navigation only when the UI consumes a completed operation.

using System;
using System.Threading;

using Unity.Profiling;

using TacticalDirector.SeasonSave;
using TacticalDirector.Transfers;
using TacticalDirector.UiFramework;

namespace TacticalDirector.ClientApp
{
    /// <summary>
    /// UI-thread coordinator for the independent P7b career route. The worker exclusively owns the
    /// sources, holder and slot store during an operation; registered sources expose only cached
    /// immutable views. Call <see cref="Refresh"/> on the UI thread to accept completion. No Unity API
    /// is called by the worker, and no new career-to-match navigation is introduced (D-P7-6).
    /// </summary>
    public sealed class ClientCareerCoordinator : IViewModelSource<CareerHomeViewModel>,
        IViewModelSource<NewCareerViewModel>, IViewModelSource<LoadCareerViewModel>,
        IViewModelSource<TransferMarketViewModel>, IViewModelSource<ClubFinancesViewModel>,
        IViewModelSource<CareerSquadViewModel>, ICommandDispatcher, IDisposable
    {
        private static readonly ProfilerMarker RefreshMarker = new ProfilerMarker("ClientCareerCoordinator.Refresh");
        private readonly string _directory;
        private readonly CareerScreenText _screenText;
        private readonly RoundResolutionMode _mode;
        private readonly Action<Action> _schedule;
        private readonly object _lifetimeGate = new object();
        private readonly CancellationTokenSource _shutdown = new CancellationTokenSource();
        private readonly CareerSessionHolder _holder = new CareerSessionHolder();
        private ClientScreenFlow _flow;
        private CareerSaveSlots _slots;
        private CareerHomeSource _homeSource;
        private NewCareerSetup _setup;
        private LoadCareerSource _loadSource;
        private TransferMarketSource _transferSource;
        private ClubFinancesSource _financesSource;
        private readonly CareerSquadSource _squadSource;
        private SeasonCommandDispatcher _dispatcher;
        private TransferResult _workerTransferResult;   // written and read on the worker only
        private Completion _completion;
        private Action _afterSuccess;
        private ScreenId _operationScreen;
        private bool _initialized;
        private volatile bool _disposed;
        private bool _workerActive;
        private bool _isWriting;

        private sealed class WriteLease : IDisposable
        {
            private readonly ClientCareerCoordinator _owner;

            internal WriteLease(ClientCareerCoordinator owner) => _owner = owner;

            public void Dispose()
            {
                lock (_owner._lifetimeGate)
                {
                    _owner._isWriting = false;
                    Monitor.PulseAll(_owner._lifetimeGate);
                }
            }
        }

        /// <summary>Names the projected views for failure reporting and the test seam.</summary>
        internal enum ProjectionKind
        {
            Home,
            NewCareer,
            Load,
            TransferMarket,
            Finances,
            Squad,
        }

        private sealed class Completion
        {
            internal bool HasSnapshot;
            internal bool Initialized;
            // Keep the last good snapshot for the existing independently projected views.
            // Squad is cleared on a failed projection because readiness information may have changed.
            internal bool HasHome;
            internal CareerHomeViewModel Home;
            internal bool HasNewCareer;
            internal NewCareerViewModel NewCareer;
            internal bool HasLoad;
            internal LoadCareerViewModel Load;
            internal bool HasTransferMarket;
            internal TransferMarketViewModel TransferMarket;
            internal bool HasFinances;
            internal ClubFinancesViewModel Finances;
            internal CareerSquadViewModel Squad;
            internal TransferResult TransferResult;
            internal string Error;
            internal string ProjectionError;
        }

        // Test seams (internal): called on the worker, before the work and before each projection. A throw is
        // handled exactly like a real failure of that step.
        internal Action WorkProbe;
        internal Action<ProjectionKind> ProjectionProbe;
        internal Action WriteAdmissionProbe;
        internal Action AfterSaveSwapProbe;
        internal Action WriteDrainProbe;

        /// <summary>Creates a coordinator without touching disk; call Initialize after flow composition.</summary>
        public ClientCareerCoordinator(string directory,
            RoundResolutionMode mode = RoundResolutionMode.ManagedThroughEngine)
            : this(directory, mode, Schedule)
        {
        }

        /// <summary>Creates a coordinator with the host's admitted localized career copy.</summary>
        public ClientCareerCoordinator(string directory, CareerScreenText screenText,
            RoundResolutionMode mode = RoundResolutionMode.ManagedThroughEngine)
            : this(directory, mode, Schedule, screenText)
        {
        }

        // The production consumer uses the ThreadPool; tests explicitly park/complete the same work
        // to prove that cached UI reads never enter the live sources during an operation.
        internal ClientCareerCoordinator(string directory, RoundResolutionMode mode, Action<Action> schedule, CareerScreenText screenText = null)
        {
            if (string.IsNullOrWhiteSpace(directory)) throw new ArgumentException("A career directory is required.", nameof(directory));
            if (!Enum.IsDefined(typeof(RoundResolutionMode), mode)) throw new ArgumentOutOfRangeException(nameof(mode));
            _directory = directory;
            _screenText = screenText ?? new CareerScreenText();
            _mode = mode;
            _squadSource = new CareerSquadSource(_holder);
            _schedule = schedule ?? throw new ArgumentNullException(nameof(schedule));
        }

        /// <summary>
        /// The lifetime-fixed admitted career copy shared with its UI binding. The binding must use this
        /// instance rather than constructing a separate base-locale formatter, so labels and coordinator
        /// errors cannot disagree about the selected locale.
        /// </summary>
        public CareerScreenText ScreenText => _screenText;

        /// <summary>Cached Career Home snapshot; progress is blocked immediately when work is accepted.</summary>
        public CareerHomeViewModel Home { get; private set; }
        /// <summary>Cached club-choice snapshot.</summary>
        public NewCareerViewModel NewCareer { get; private set; }
        /// <summary>Cached save-browser snapshot; no filesystem read occurs in this getter.</summary>
        public LoadCareerViewModel Load { get; private set; }
        /// <summary>Cached Transfers snapshot (§5-P8), refreshed after every career operation.</summary>
        public TransferMarketViewModel TransferMarket { get; private set; }
        /// <summary>Cached Club Finances snapshot (§5-P8), refreshed after every career operation.</summary>
        public ClubFinancesViewModel Finances { get; private set; }

        /// <summary>Latest immutable snapshot for the Squad and Availability screens.</summary>
        public CareerSquadViewModel Squad { get; private set; }
        /// <summary>
        /// The result line of the last <see cref="SubmitTransfer"/> (M3): the submitted offer plus #31's typed
        /// outcome, or a typed refusal (<see cref="TransferResult.Issue"/>) before the mutation seam. <c>default</c> (no value) after any other operation or move, and when the worker failed
        /// (then <see cref="LastError"/> says why).
        /// </summary>
        public TransferResult LastTransferResult { get; private set; }
        /// <summary>True from operation acceptance through UI consumption, including a queued-but-not-started worker.</summary>
        public bool IsBusy { get; private set; }
        /// <summary>True after slot recovery and source creation complete successfully.</summary>
        public bool IsInitialized => _initialized;
        /// <summary>Persistent operation/load error, cleared only after a successful operation.</summary>
        public string LastError { get; private set; }
        /// <summary>
        /// Why one or more cached views could not be refreshed after the last operation (M1), or null. The
        /// committed mutation outcome still publishes. Squad is cleared if its readiness data could not be read.
        /// An entry whose Home projection fails releases the held career and reports LastError instead.
        /// Replaced by every completed operation, so a later clean refresh clears it.
        /// </summary>
        public string LastProjectionError { get; private set; }
        /// <summary>UI change counter; idle polling does not allocate or increment it.</summary>
        public int Revision { get; private set; }
        /// <summary>Whether Main Menu can start Continue now.</summary>
        public bool CanContinue => !_disposed && _initialized && !IsBusy &&
            _flow.Current == ClientScreens.MainMenu && Load.CanContinue;
        /// <summary>Whether the selected club can be started now.</summary>
        public bool CanStart => !_disposed && _initialized && !IsBusy &&
            _flow.Current == ClientScreens.NewCareer && NewCareer.HasSelection;

        CareerHomeViewModel IViewModelSource<CareerHomeViewModel>.Project() => Home;
        NewCareerViewModel IViewModelSource<NewCareerViewModel>.Project() => NewCareer;
        LoadCareerViewModel IViewModelSource<LoadCareerViewModel>.Project() => Load;
        TransferMarketViewModel IViewModelSource<TransferMarketViewModel>.Project() => TransferMarket;
        ClubFinancesViewModel IViewModelSource<ClubFinancesViewModel>.Project() => Finances;
        CareerSquadViewModel IViewModelSource<CareerSquadViewModel>.Project() => Squad;

        /// <summary>Lifetime-stable Career Home registration; dispatch is queued rather than run on the UI thread.</summary>
        public ScreenRegistration HomeRegistration => new ScreenRegistration(ClientScreens.CareerHome, this, this);
        /// <summary>Lifetime-stable New Career registration over the cached club-choice view.</summary>
        public ScreenRegistration NewRegistration => new ScreenRegistration(ClientScreens.NewCareer, this, null);
        /// <summary>Lifetime-stable Load Career registration over the cached slot view.</summary>
        public ScreenRegistration LoadRegistration => new ScreenRegistration(ClientScreens.LoadCareer, this, null);
        /// <summary>Lifetime-stable Transfers registration over the cached market view; offers go through <see cref="SubmitTransfer"/>.</summary>
        public ScreenRegistration TransfersRegistration => new ScreenRegistration(ClientScreens.Transfers, this, null);
        /// <summary>Lifetime-stable read-only Club Finances registration.</summary>
        public ScreenRegistration FinancesRegistration => new ScreenRegistration(ClientScreens.ClubFinances, this, null);

        /// <summary>Lifetime-stable read-only Squad registration.</summary>
        public ScreenRegistration SquadRegistration => new ScreenRegistration(ClientScreens.CareerSquad, this, null);
        /// <summary>Lifetime-stable read-only Availability registration.</summary>
        public ScreenRegistration AvailabilityRegistration => new ScreenRegistration(ClientScreens.CareerAvailability, this, null);

        internal void AttachFlow(ClientScreenFlow flow)
        {
            if (_disposed) throw new ObjectDisposedException(nameof(ClientCareerCoordinator));
            if (_flow != null) throw new InvalidOperationException("Career coordinator already belongs to a shell.");
            if (flow == null || !flow.HasSeasonInspectionScreens)
                throw new ArgumentException("A complete career flow with Squad and Availability is required.", nameof(flow));
            _flow = flow;
        }

        /// <summary>Recovers the slot store and scans saves off-thread; may be retried after a failed initialization.</summary>
        public void Initialize()
        {
            RequireScreen(ClientScreens.MainMenu, false);
            if (_initialized) throw new InvalidOperationException("Career storage is already initialized.");
            Begin(() =>
            {
                var slots = new CareerSaveSlots(_directory, AcquireWrite)
                {
                    AfterSaveSwapProbe = () => AfterSaveSwapProbe?.Invoke(),
                };
                var home = new CareerHomeSource(_holder);
                var setup = new NewCareerSetup(_holder, slots, _mode);
                var load = new LoadCareerSource(_holder, slots, _mode);
                var transfers = new TransferMarketSource(_holder);
                var finances = new ClubFinancesSource(_holder);
                _transferSource = transfers;
                _financesSource = finances;
                _slots = slots;
                _homeSource = home;
                _setup = setup;
                _loadSource = load;
                _dispatcher = new SeasonCommandDispatcher(_holder);
                return true;
            });
        }

        /// <summary>Opens the club-choice form and generates its preview off-thread using host-supplied entropy.</summary>
        public void OpenNewCareer(ulong seed)
        {
            RequireScreen(ClientScreens.MainMenu);
            _flow.OpenNewCareer();
            _setup.Clear();
            NewCareer = default;
            Begin(() => { _setup.Prepare(seed); return true; });
        }

        /// <summary>Selects a club in the completed preview; no live season state is read.</summary>
        public void SelectClub(int clubId)
        {
            RequireScreen(ClientScreens.NewCareer);
            _setup.Select(clubId);
            NewCareer = _setup.Project();
            Revision++;
        }

        /// <summary>Creates/autosaves the chosen career off-thread; navigates only after successful UI publication.</summary>
        public void StartCareer()
        {
            RequireScreen(ClientScreens.NewCareer);
            if (!NewCareer.HasSelection) throw new InvalidOperationException("Select a club before starting.");
            Begin(() => { _setup.Start(); RefreshSlots(); return true; }, _flow.StartCareer);
        }

        /// <summary>Discards the form's navigation; the next entry prepares a fresh preview.</summary>
        public void CancelNewCareer()
        {
            RequireScreen(ClientScreens.NewCareer);
            _flow.CancelNewCareer();
            Revision++;
        }

        /// <summary>Opens the picker and refreshes its slot states off-thread.</summary>
        public void OpenLoadCareer()
        {
            RequireScreen(ClientScreens.MainMenu);
            _flow.OpenLoadCareer();
            Begin(() => { _loadSource.Refresh(); return true; });
        }

        /// <summary>Returns from the idle picker to Main Menu.</summary>
        public void CancelLoadCareer()
        {
            RequireScreen(ClientScreens.LoadCareer);
            _flow.CancelLoadCareer();
            Revision++;
        }

        /// <summary>Loads one slot; failure keeps the current career and picker with a persistent reason.</summary>
        public void LoadCareer(CareerSaveSlot slot)
        {
            RequireScreen(ClientScreens.LoadCareer);
            if (!Enum.IsDefined(typeof(CareerSaveSlot), slot)) throw new ArgumentOutOfRangeException(nameof(slot));
            Begin(() => _loadSource.TryLoad(slot), _flow.EnterLoadedCareer);
        }

        /// <summary>
        /// Permanently deletes one save off-thread. <paramref name="confirmed"/> is the picker row that the player
        /// confirmed; a slot that holds another save by then is left alone, with the reason.
        /// </summary>
        /// <exception cref="InvalidOperationException">The slot is empty, or the picker is not open and idle.</exception>
        public void DeleteSave(CareerSlotSummary confirmed)
        {
            RequireScreen(ClientScreens.LoadCareer);
            if (!Enum.IsDefined(typeof(CareerSaveSlot), confirmed.Slot)) throw new ArgumentOutOfRangeException(nameof(confirmed));
            if (confirmed.State == CareerSlotState.Empty)
                throw new InvalidOperationException("There is no save to delete.");
            Begin(() => _loadSource.TryDelete(in confirmed));
        }

        /// <summary>Loads the latest loadable slot directly; does not route through the picker.</summary>
        public void ContinueCareer()
        {
            RequireScreen(ClientScreens.MainMenu);
            Begin(() => _loadSource.TryContinue(), _flow.ContinueCareer);
        }

        /// <summary>Queues the one legal progress action shown by the cached Home projection.</summary>
        public void Progress()
        {
            RequireScreen(ClientScreens.CareerHome);
            ManagerIntent intent = CareerProgress.IntentFor(Home.NextAction);
            Dispatch(in intent);
        }

        /// <inheritdoc />
        public void Dispatch(in ManagerIntent intent)
        {
            RequireScreen(ClientScreens.CareerHome);
            if (!IntentRouting.IsSeasonIntent(intent.Kind) || CareerProgress.ActionFor(intent.Kind) != Home.NextAction)
                throw new InvalidOperationException("Only the currently offered season action may be dispatched.");
            ManagerIntent accepted = intent;
            Begin(() => { _dispatcher.Dispatch(in accepted, _shutdown.Token); RefreshSlots(); return true; });
        }

        /// <summary>Writes one manual slot off-thread; an autosave write is never exposed as a manual request.</summary>
        public void SaveTo(CareerSaveSlot slot)
        {
            RequireScreen(ClientScreens.CareerHome);
            if (!Enum.IsDefined(typeof(CareerSaveSlot), slot) || slot == CareerSaveSlot.Autosave)
                throw new ArgumentOutOfRangeException(nameof(slot), "Choose a manual slot.");
            Begin(() => { _holder.Require().SaveTo(slot); RefreshSlots(); return true; });
        }

        /// <summary>Opens the managed roster and automatic lineup preview from Career Home.</summary>
        public void OpenCareerSquad()
        {
            RequireScreen(ClientScreens.CareerHome);
            _flow.OpenCareerSquad();
            Revision++;
        }

        /// <summary>Returns from Squad to Career Home.</summary>
        public void CloseCareerSquad()
        {
            RequireScreen(ClientScreens.CareerSquad);
            _flow.CloseCareerSquad();
            Revision++;
        }

        /// <summary>Opens the current injuries and league bans from Career Home.</summary>
        public void OpenCareerAvailability()
        {
            RequireScreen(ClientScreens.CareerHome);
            _flow.OpenCareerAvailability();
            Revision++;
        }

        /// <summary>Returns from Availability to Career Home.</summary>
        public void CloseCareerAvailability()
        {
            RequireScreen(ClientScreens.CareerAvailability);
            _flow.CloseCareerAvailability();
            Revision++;
        }

        /// <summary>Career Home → Transfers; the market snapshot is already current (refreshed after every operation).</summary>
        public void OpenTransfers()
        {
            RequireScreen(ClientScreens.CareerHome);
            _flow.OpenTransfers();
            LastTransferResult = default;
            Revision++;
        }

        /// <summary>Transfers → Career Home; nothing is pending, so leaving abandons nothing.</summary>
        public void CloseTransfers()
        {
            RequireScreen(ClientScreens.Transfers);
            _flow.CloseTransfers();
            LastTransferResult = default;
            Revision++;
        }

        /// <summary>Career Home → the read-only Club Finances screen.</summary>
        public void OpenClubFinances()
        {
            RequireScreen(ClientScreens.CareerHome);
            _flow.OpenClubFinances();
            Revision++;
        }

        /// <summary>Club Finances → Career Home.</summary>
        public void CloseClubFinances()
        {
            RequireScreen(ClientScreens.ClubFinances);
            _flow.CloseClubFinances();
            Revision++;
        }

        /// <summary>
        /// Submits one buy or sell offer off-thread through <see cref="CareerSession.SubmitTransfer"/> (§5-P8).
        /// The result arrives in <see cref="LastTransferResult"/> on the next <see cref="Refresh"/>; it is not
        /// autosaved (D-P8-2). The worker diagnoses against live #31 state before submission and publishes
        /// a typed refusal on an issue. The cached TransferOfferCheck is only a UI hint. The client also
        /// bounds wages at MAX_OFFER_WAGE_PER_PERIOD pending ERR-031-016's owner decision.
        /// </summary>
        /// <exception cref="InvalidOperationException">Not on Transfers, or an operation is running (programmer
        /// errors: the UI must not offer the action).</exception>
        public void SubmitTransfer(in Offer offer)
        {
            RequireScreen(ClientScreens.Transfers);
            Offer accepted = offer;
            LastTransferResult = default;
            Begin(() =>
            {
                CareerSession session = _holder.Require();
                // Current-format saves may omit the optional #31 block. Check the live loop before
                // diagnosis, which requires wired transfers; a retained market view may be stale.
                SeasonLoop loop = session.Loop;
                if (loop.TransfersSnapshot() == null || loop.Progression == null)
                {
                    _workerTransferResult = TransferResult.FromRefusal(in accepted, TransferOfferIssue.TransfersUnavailable);
                    return true;
                }
                // ERR-031-017 / ERR-038-006: live owner diagnosis, never the cached market, is authoritative.
                TransferBidIssue issue = session.DiagnoseTransfer(in accepted);
                if (issue != TransferBidIssue.None)
                    _workerTransferResult = TransferResult.FromDiagnosis(in accepted, issue);
                else if (accepted.WagePerPeriod > ClientAppConstants.MAX_OFFER_WAGE_PER_PERIOD)
                    _workerTransferResult = TransferResult.FromRefusal(in accepted, TransferOfferIssue.WageOutOfRange);
                else
                    _workerTransferResult = TransferResult.FromOutcome(in accepted, session.SubmitTransfer(in accepted));
                return true;
            });
        }

        /// <summary>Quits the idle career context; saving is an explicit action, never implied by this move.</summary>
        public void QuitToMainMenu()
        {
            RequireScreen(ClientScreens.CareerHome);
            _flow.QuitToMainMenu();
            _holder.Clear();
            LastProjectionError = null;
            Home = default;
            TransferMarket = default;
            Finances = default;
            Squad = default;
            LastTransferResult = default;
            Revision++;
        }

        private void RequireScreen(ScreenId screen, bool requireInitialized = true)
        {
            if (_disposed) throw new ObjectDisposedException(nameof(ClientCareerCoordinator));
            if (_flow == null) throw new InvalidOperationException("Compose the career coordinator into a shell first.");
            if (IsBusy) throw new InvalidOperationException("A career operation is already running.");
            if (requireInitialized && !_initialized) throw new InvalidOperationException("Career storage is not ready.");
            if (_flow.Current != screen) throw new InvalidOperationException("This career action is not available on the current screen.");
        }

        private void RefreshSlots()
        {
            if (!_disposed) _loadSource.Refresh();
        }

        private IDisposable AcquireWrite()
        {
            WriteAdmissionProbe?.Invoke();
            var lease = new WriteLease(this);
            lock (_lifetimeGate)
            {
                _shutdown.Token.ThrowIfCancellationRequested();
                _isWriting = true;
            }
            return lease;
        }

        private void Begin(Func<bool> work, Action afterSuccess = null)
        {
            IsBusy = true;
            if (Home.HasCareer) Home = Home.WithProgressBlocked(true);
            _operationScreen = _flow.Current;
            _afterSuccess = afterSuccess;
            Revision++;
            try
            {
                _schedule(() => Complete(work));
            }
            catch (Exception exception)
            {
                lock (_lifetimeGate)
                {
                    if (!_disposed)
                        Volatile.Write(ref _completion, new Completion { Error = exception.Message });
                }
            }
        }

        private void Complete(Func<bool> work)
        {
            lock (_lifetimeGate)
            {
                if (_disposed) return;
                _workerActive = true;
            }

            var result = new Completion();
            _workerTransferResult = default;
            try
            {
                try
                {
                    WorkProbe?.Invoke();
                    _shutdown.Token.ThrowIfCancellationRequested();
                    if (!work()) result.Error = _loadSource.Project().LastError ?? "The career operation did not complete.";
                }
                catch (OperationCanceledException exception) when (_disposed && exception.CancellationToken == _shutdown.Token)
                {
                    return;
                }
                catch (Exception exception)
                {
                    result.Error = exception.Message;
                }

                // A throwing source costs only its own refresh, never the operation outcome or the other views.
                if (!_disposed && _slots != null)
                {
                    result.Initialized = true;
                    result.HasSnapshot = true;
                    result.TransferResult = _workerTransferResult;
                    result.HasHome = TryProject(ProjectionKind.Home, _homeSource, out result.Home, result);
                    result.HasNewCareer = TryProject(ProjectionKind.NewCareer, _setup, out result.NewCareer, result);
                    result.HasLoad = TryProject(ProjectionKind.Load, _loadSource, out result.Load, result);
                    result.HasTransferMarket = TryProject(ProjectionKind.TransferMarket, _transferSource, out result.TransferMarket, result);
                    result.HasFinances = TryProject(ProjectionKind.Finances, _financesSource, out result.Finances, result);
                    TryProject(ProjectionKind.Squad, _squadSource, out result.Squad, result);
                }
            }
            catch (Exception exception)
            {
                // A failure while assembling the completion must not escape the worker.
                result.ProjectionError = Note(result.ProjectionError, exception.Message);
            }
            finally
            {
                lock (_lifetimeGate)
                {
                    _workerActive = false;
                    if (_disposed) ReleaseWorkerState();
                    else Volatile.Write(ref _completion, result);
                }
            }
        }

        private bool TryProject<T>(ProjectionKind kind, IViewModelSource<T> source, out T view, Completion result)
            where T : struct
        {
            view = default;
            if (_disposed) return false;
            try
            {
                ProjectionProbe?.Invoke(kind);
                if (_disposed) return false;
                view = source.Project();
                return true;
            }
            catch (Exception exception)
            {
                result.ProjectionError = Note(result.ProjectionError, kind + ": " + exception.Message);
                return false;
            }
        }

        private static string Note(string existing, string next) => existing == null ? next : existing + " " + next;

        /// <summary>Accepts a finished immutable snapshot on the UI thread, then performs its named navigation.</summary>
        public void Refresh()
        {
            using (RefreshMarker.Auto())
            {
                if (_disposed || !IsBusy) return;
                Completion result = Interlocked.Exchange(ref _completion, null);
                if (result == null) return;
                if (result.HasSnapshot)
                {
                    // A view whose projection failed keeps its last good value (M1); Home alone must be unblocked.
                    if (result.HasHome) Home = result.Home;
                    else if (Home.HasCareer) Home = Home.WithProgressBlocked(false);
                    if (result.HasNewCareer) NewCareer = result.NewCareer;
                    if (result.HasLoad) Load = result.Load;
                    if (result.HasTransferMarket) TransferMarket = result.TransferMarket;
                    if (result.HasFinances) Finances = result.Finances;
                    // Old availability could imply an injured or suspended player is eligible.
                    Squad = result.Squad;
                    LastTransferResult = result.TransferResult;
                    _initialized = result.Initialized;
                }
                else if (Home.HasCareer) Home = Home.WithProgressBlocked(false);
                LastProjectionError = result.ProjectionError;
                LastError = result.Error;
                IsBusy = false;
                Action navigation = _afterSuccess;
                _afterSuccess = null;
                Revision++;
                // An entry has committed a career but cannot show it. Release that session so form and
                // holder agree; the autosave remains available for Continue after the projection recovers.
                if (navigation != null && result.HasSnapshot && !result.HasHome)
                {
                    LastError = _screenText.Label("entry.failed");
                    _holder.Clear();
                    Home = default;
                    TransferMarket = default;
                    Finances = default;
                    Squad = default;
                    return;
                }
                if (_flow.Current != _operationScreen)
                {
                    const string staleScreen = "Career operation completed after its screen changed; navigation was refused.";
                    LastError = LastError == null ? staleScreen : LastError + " " + staleScreen;
                    return;
                }
                if (LastError == null) navigation?.Invoke();
            }
        }

        private static void Schedule(Action work)
        {
            if (!ThreadPool.QueueUserWorkItem(_ => work()))
                throw new InvalidOperationException("The career worker could not be scheduled.");
        }

        private void ReleaseWorkerState()
        {
            _holder.Clear();
            _shutdown.Dispose();
        }

        /// <summary>Requests shutdown and waits only for an already admitted filesystem mutation.
        /// Running work retains its in-memory state until it exits, without publishing a completion.</summary>
        public void Dispose()
        {
            lock (_lifetimeGate)
            {
                if (!_disposed)
                {
                    _disposed = true;
                    _shutdown.Cancel();
                    _completion = null;
                    _afterSuccess = null;
                    if (!_workerActive) ReleaseWorkerState();
                }

                // Waiting releases the gate so the writer can finish the pair or its rollback.
                while (_isWriting)
                {
                    WriteDrainProbe?.Invoke();
                    Monitor.Wait(_lifetimeGate);
                }
            }
        }
    }
}

#region VersionHistory
// | Version | Date       | Author | Notes |
// | 1.0     | 2026-11-03 | —      | P7b worker ownership, immutable publication and guarded career navigation. |
// | 1.1     | 2026-11-04 | —      | Preserve the operation error when stale-screen navigation is refused. |
// | 1.2     | 2026-11-05 | —      | §5-P8: Transfers / Club Finances registrations, worker snapshots, four moves and SubmitTransfer (typed outcome, no autosave); flow must carry nine screens. |
// | 1.3     | 2026-11-05 | —      | H1: SubmitTransfer refuses out-of-range terms (fee/wage < 0, wage > [CROSS] MAX_OFFER_WAGE_PER_PERIOD, length < 1) before Begin; nothing reaches the worker. |
// | 1.4     | 2026-11-05 | —      | M1: the five views project independently (a failing one keeps its last good view; LastProjectionError records it apart from LastError); the transfer result always publishes. M2: SubmitTransfer refuses player-reachable offer mistakes synchronously through TransferOfferCheck (typed, no exception, nothing queued); the H1 term checks moved into it. M3: LastTransferOutcome replaced by LastTransferResult (offer + outcome or typed refusal). |
// | 1.5 | 2026-11-05 | — | T1 owner diagnosis and budget headroom; ERR-031-017 / ERR-030-059 / ERR-038-006. |
// | 1.6 | 2026-11-05 | — | T2: visible projection errors and consistent failed-entry rollback. |
// | 1.7 | 2026-11-05 | — | AR-1 M1: check live transfer capability before owner diagnosis and publish TransfersUnavailable for supported optional-empty saves. |
// | 1.8 | 2026-11-05 | — | AR-3 M1: expose the admitted career formatter to the Unity view binding, preventing duplicate default-locale construction. |
// | 1.9 | 2026-11-18 | — | Prevent a failed preview from publishing an earlier career setup. |
// | 1.10 | 2026-11-18 | — | Cancel the worker and drain only an admitted filesystem mutation at shutdown. |
// | 1.11 | 2026-11-18 | — | Restore the completion error boundary and expose the writer drain checkpoint to tests. |
// | 1.12 | 2026-12-21 | — | Publish the career squad snapshot and route both read-only screens. |
// | 1.13 | 2026-12-21 | — | Expose read-only registrations and require a complete flow at attachment. |
// | 1.14 | 2026-12-31 | — | Delete a save from the Load Career picker. |
// | 1.15 | 2026-12-31 | — | PR #607 review: DeleteSave takes the confirmed picker row. |
#endregion
