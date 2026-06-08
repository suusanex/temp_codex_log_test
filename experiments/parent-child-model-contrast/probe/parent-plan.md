# Parent Plan

## Goal

Verify parent/child model contrast on the App/Desktop path.

## Acceptance conditions

1. Parent Hook model is `gpt-5.5`.
2. `slice-prep` configured model is `gpt-5.4` and Hook model is `gpt-5.4`.
3. `slice-impl` configured model is `gpt-5.4` and Hook model is `gpt-5.4`.
4. `slice-impl` owns the only implementation edit.

## Non-goals

- Do not re-run the full 3-layer experiment.
- Do not inspect CLI non-interactive behavior.
