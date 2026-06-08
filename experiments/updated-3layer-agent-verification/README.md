# Updated 3-Layer Agent Verification

This experiment verifies the updated 3-layer agent setup on the App/Desktop thread path.

Primary checks:

1. `slice-prep` and `slice-impl` load updated top-level TOML execution settings.
2. Hook log `model` matches the configured `gpt-5.4` expectation.
3. `slice-prep` stops without implementation in `PREP_ONLY`.
4. `slice-impl` owns the only file edit in `DELEGATED_IMPLEMENTATION`.
5. Parent orchestration does not perform delegated implementation edits.

Artifacts in this folder are the repository-tracked evidence for this run.
