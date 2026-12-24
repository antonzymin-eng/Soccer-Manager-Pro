// File:     src/season-save/SeasonSaveBlobs.cs
// Created:  2026-07-22
// Modified: 2026-12-22 (#43 T1)
// Prior-Modified: 2026-10-20 (L2 doc drift — class summary FR list names #31 FR-TX-012)
//           Prior: 2026-10-18 (#31 T1 — gains TransfersBlob)
//           Prior: 2026-09-10 (#40 T1b, ERR-030-049 — gains FinanceBlob)
//           Prior: 2026-08-13 (#44 T1, roadmap C1 — gains DisciplineBlob)
// Author:   —
// Spec:     Unified season save file (docs/tracking/unified-season-save-design.md) KD-2 / KD-7 / §4;
//           Season & Competition Loop #30 Appendix B (frame), FR-SN-019; Training System #29 FR-TR-018;
//           Injuries & Medical #41 FR-MD-017; Discipline & Suspensions #44 Appendix B;
//           Club Finances & Economy #40 FR-FN-020/021, §7.1 T1b; Transfers #31 FR-TX-012, §7.1 T1;
//           Code Standards #20
// Purpose:  The deframe result of a season save blob: the ten opaque sub-blobs (the living-world
//           composite, the season state, the #29 training block, the #41 medical block, the #30
//           appearance block, the #28 career-state block, the #44 discipline block, the #40 finance
//           block, the #31 transfers block, and — when present
//           — the match save). Pure bytes; the codec never reconstructs objects (that is
//           SeasonSaveManager), so it stays free of match-engine / living-world / season-state types.

namespace TacticalDirector.SeasonSave
{
    /// <summary>
    /// The opaque sub-blobs a season save carries (unified-season-save-design.md KD-2 + #30
    /// FR-SN-019 + #29 FR-TR-018 + #41 FR-MD-017 + #28 FR-PG-017 + #44 Appendix B + #40 FR-FN-020 + #31 FR-TX-012): the living-world composite
    /// (<see cref="WorldBlob"/>), the season state (<see cref="SeasonBlob"/>), the #29 training block
    /// (<see cref="TrainingBlob"/>), the #41 medical block (<see cref="MedicalBlob"/>), the #30
    /// appearance block (<see cref="AppearanceBlob"/>), the #28 career-state block
    /// (<see cref="ProgressionBlob"/>), the #44 discipline block (<see cref="DisciplineBlob"/>) and the
    /// #40 finance block (<see cref="FinanceBlob"/>) and the #31 transfers block (<see cref="TransfersBlob"/>)
    /// plus the #43 competition block (<see cref="CompetitionBlob"/>, present in v9)
    /// and the match save (<see cref="MatchBlob"/>, <c>null</c> when the season had no
    /// in-progress match — KD-3). Produced by <see cref="SeasonSaveCodec.Decode"/>;
    /// <see cref="SeasonSaveManager"/> reconstructs the actual <c>WorldStore</c> /
    /// <see cref="SeasonState"/> / training + medical state / <c>MatchEngine</c> from them. Kept opaque
    /// so the codec never parses any blob's internals (each keeps its own version gate).
    /// </summary>
    public readonly struct SeasonSaveBlobs
    {
        /// <summary>The living-world composite blob (<c>WorldStore.Snapshot()</c>). Never null.</summary>
        public readonly byte[] WorldBlob;

        /// <summary>The season-state blob (<see cref="SeasonStateCodec.Encode"/>). Never null — unlike
        /// the match, a season save always carries a season (FR-SN-019/021).</summary>
        public readonly byte[] SeasonBlob;

        /// <summary>The #29 training block
        /// (<see cref="TacticalDirector.TrainingSystem.TrainingSaveCodec.Encode"/>). Never null; a game
        /// tracking no training state carries a well-formed zero-club block (FR-TR-018).</summary>
        public readonly byte[] TrainingBlob;

        /// <summary>The #41 medical block
        /// (<see cref="TacticalDirector.InjuriesMedical.MedicalSaveCodec.Encode"/>). Never null; a game
        /// tracking no medical state carries a well-formed zero-club block (FR-MD-017).</summary>
        public readonly byte[] MedicalBlob;

        /// <summary>The #30 appearance block (<see cref="AppearanceSaveCodec.Encode"/>). Never null; a
        /// game tracking no appearances carries a well-formed zero-club block (#30 Appendix B).</summary>
        public readonly byte[] AppearanceBlob;

        /// <summary>The #28 career-state block
        /// (<see cref="TacticalDirector.PlayerProgression.ProgressionSaveCodec.Encode"/>). Never null; a
        /// game tracking no careers carries a well-formed zero-club block (FR-PG-017). Unlike its
        /// siblings this block carries the evolving <c>PlayerRecord</c> set itself (#28 KD-4).</summary>
        public readonly byte[] ProgressionBlob;

        /// <summary>The #44 discipline block
        /// (<see cref="TacticalDirector.Discipline.DisciplineSaveCodec.Encode"/>). Never null; a game
        /// tracking no cards carries a well-formed zero-entry block (#44 Appendix B).</summary>
        public readonly byte[] DisciplineBlob;

        /// <summary>The #40 finance block
        /// (<see cref="TacticalDirector.ClubFinances.ClubFinancesSaveCodec.Encode"/>). Never null; a
        /// game whose clubs have no finance entries yet carries a well-formed zero-club block
        /// (#40 FR-FN-020). Populated from #40 T2, when #30's bootstrap creates one entry per
        /// club.</summary>
        public readonly byte[] FinanceBlob;

        /// <summary>The #31 transfers block
        /// (<see cref="TacticalDirector.Transfers.TransfersSaveCodec.Encode"/>). Never null; a game with no
        /// #31 subsystem wired carries a well-formed zero-club block (#31 FR-TX-012).</summary>
        public readonly byte[] TransfersBlob;

        /// <summary>The opaque #43 block, or null for the legacy v8 frame.</summary>
        public readonly byte[] CompetitionBlob;

        /// <summary>The match save blob (<c>MatchSaveManager.Encode</c>), or <c>null</c> if the season
        /// had no in-progress match (KD-3).</summary>
        public readonly byte[] MatchBlob;

        /// <summary>Constructs the deframed sub-blobs.</summary>
        public SeasonSaveBlobs(
            byte[] worldBlob,
            byte[] seasonBlob,
            byte[] trainingBlob,
            byte[] medicalBlob,
            byte[] appearanceBlob,
            byte[] progressionBlob,
            byte[] disciplineBlob,
            byte[] financeBlob,
            byte[] transfersBlob,
            byte[] competitionBlob,
            byte[] matchBlob)
        {
            WorldBlob = worldBlob;
            SeasonBlob = seasonBlob;
            TrainingBlob = trainingBlob;
            MedicalBlob = medicalBlob;
            AppearanceBlob = appearanceBlob;
            ProgressionBlob = progressionBlob;
            DisciplineBlob = disciplineBlob;
            FinanceBlob = financeBlob;
            TransfersBlob = transfersBlob;
            CompetitionBlob = competitionBlob;
            MatchBlob = matchBlob;
        }
    }
}

#region VersionHistory
// | Version | Date       | Author | Notes                                                            |
// | 1.0     | 2026-07-22 | —      | Initial implementation.                                          |
// | 1.1     | 2026-07-25 | —      | #30 T1: gains SeasonBlob (always present) — the third sub-blob.   |
// | 1.2     | 2026-08-06 | —      | #29/#41 T1: gains TrainingBlob + MedicalBlob (both always        |
// |         |            |        | present) — the fourth and fifth sub-blobs.                        |
// | 1.3     | 2026-08-07 | —      | Balance pass D2: gains AppearanceBlob (always present) — the     |
// |         |            |        | sixth sub-blob (ERR-041-010(b)).                                  |
// | 1.4     | 2026-08-08 | —      | #28 T1: gains ProgressionBlob (always present) — the seventh     |
// |         |            |        | sub-blob, and the first to carry roster data (KD-4).             |
// | 1.5     | 2026-08-13 | —      | #44 T1 (roadmap C1): gains DisciplineBlob (always present) —     |
// |         |            |        | the eighth sub-blob.                                              |
// | 1.6     | 2026-09-10 | —      | #40 T1b (ERR-030-049): gains FinanceBlob (always present) —      |
// |         |            |        | the ninth sub-blob.                                               |
// | 1.7     | 2026-10-18 | —      | #31 T1: gains TransfersBlob (always present) — the tenth sub-blob. |
// | 1.8     | 2026-10-20 | —      | L2 doc drift (comments only): the class summary's FR list now cites #31 FR-TX-012. |
// | 1.9 | 2026-12-22 | — | Compose the competition registry in the season save. |
#endregion
