# Test Plan

## Scope

- Primary path: App/Desktop thread path only
- Out of scope for primary verdict: CLI non-interactive / `codex exec`

## Steps

1. Run preflight and record execution settings, log path, and log field availability.
2. Run a minimal read-only `slice-prep` call to verify `gpt-5.4` model observation.
3. Run a `PREP_ONLY` delegation pass and confirm no `apply_patch`.
4. Run a `DELEGATED_IMPLEMENTATION` pass and confirm `slice-impl` owns the only `apply_patch`.
5. Check for parent or unassigned direct edit violations.
6. Record findings without fixing production agent definitions.
