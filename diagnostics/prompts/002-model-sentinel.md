# Prompt 002: Model Sentinel

## Purpose

Compare `configured_model`, `observed_agent_claim`, and `hook_model`.

## Parent prompt

1. Run `slice-prep` with no explicit model override.
2. Run `slice-impl` with no explicit model override.
3. Record:
   - first marker lines from the agent output
   - `SubagentStart` and `SubagentStop` `hook_model`
   - any related `PostToolUse` `hook_model`
4. Use `diagnostics/scripts/analyze-diagnostics.cs` to classify:
   - `hook_model_matches_expected`
   - `hook_model_matches_parent`
   - `unknown`
