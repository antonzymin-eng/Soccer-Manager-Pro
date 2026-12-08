# #441 ERR-010-007 Linux validation receipts

Captured December 7, 2026 on the Linux .NET 8.0.428 Unity shim. The tested source was
`b6ed37576e527f0948a4ec5b10fd663957e1f5a0` with base
`79d439a6c016c05834d4020b19b55e4aed403928`.

The local gate console reports 4,945 passes, 229 skips and zero failures across 37 suites.
The archived TRX case rows contain 4,945 Passed and 250 NotExecuted results. Those
reports agree on passes and failures and count skips differently. The MatchEngine TRX records `sim_match_engine_header_trigger_reaches_contact_in_full_match`
as Passed in **2 min 50.386 s** of wall time against the test's 20-minute timeout.
The coverage resolver included 21 assemblies through changed test projects' production
references. The repository cap is eight assemblies, so this run measured no coverage.
[Gate output](local-pr-gate.txt)

| File | Contents |
|---|---|
| `local-pr-gate.txt` | Complete local console output from `tools/run-tests-local.sh --pr` |
| `local-pr-gate.exit` | Process exit status |
| `local-pr-gate-trx.tar.xz` | All 37 original TRX reports, with case-level outcomes and elapsed times |
| `pr-coverage.runsettings` | Generated sentinel settings for the coverage-scope fallback |
| `local-six-seed.txt` | The separate Release shim corpus rerun at the same source revision |

Reproduce the functional run with the pinned base reference.

```bash
TD_APPROVAL_BASE_REF=79d439a6c016c05834d4020b19b55e4aed403928 \
  bash tools/run-tests-local.sh --pr
```

Inspect the preserved reports and test duration.

```bash
sha256sum -c SHA256SUMS
tar -tf local-pr-gate-trx.tar.xz
xz -dc local-pr-gate-trx.tar.xz | tar -xOf - \
  _96beef5f9024_2026-12-07_12_39_20.trx |
  rg 'UnitTestResult .*sim_match_engine_header_trigger_reaches_contact_in_full_match'
```

The six-seed log records three executed headers, no live-attempt overwrites and no mixed
Hand/Head contests. The Linux receipts leave pinned Unity validation and certified FR-PO-052
performance pending. [#441 measurement record](../../header-reachability-441-counters.md#pr-gate-and-corpus-rerun)
