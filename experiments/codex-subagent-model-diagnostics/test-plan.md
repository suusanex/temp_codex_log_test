# Test Plan

1. Record preflight facts in `run-log.md`.
2. Use instrumented `slice-prep` and `slice-impl` wrappers to confirm repository-level agent instructions are read.
3. Extract matching Hook records with `diagnostics/scripts/analyze-diagnostics.cs`.
4. Re-run the `slice-prep` sentinel under parent sessions with different parent models.
5. Execute a minimal parent -> `slice-prep` -> parent review -> `slice-impl` probe and verify `apply_patch` attribution.
6. Summarize conclusions and remaining unknowns in `findings.md` and `next-actions.md`.
