# Findings

## Summary

- Overall verdict: PASS
- Confidence: medium
- Most important evidence:
  - `slice-prep` Hook log showed `hook_model = gpt-5.4` across `SubagentStart`, related `PostToolUse`, and `SubagentStop`
  - `slice-prep` stopped at `READY_FOR_PARENT_REVIEW` with no `apply_patch`
  - `slice-impl` Hook log showed `hook_model = gpt-5.4` and the only delegated implementation `apply_patch` was attributed to `agent_type = slice-impl`
  - parent final gate added no further implementation

## Checks

| Check | Result | Evidence | Notes |
| --- | --- | --- | --- |
| Updated agent definitions loaded | PASS | `.codex/agents/slice-prep.toml` and `.codex/agents/slice-impl.toml` expose top-level `model`, `model_reasoning_effort`, `sandbox_mode` | `slice-prep` and `slice-impl` both configured to `gpt-5.4` / `medium` |
| gpt-5.4 migration removed or inactive | PASS | user-level config has no `notice.model_migrations` entry for `gpt-5.4 -> gpt-5.5`; Hook log observed `gpt-5.4` | App/Desktop primary path only |
| slice-prep delegated | PASS | run `019ea53a-0a26-7710-b40c-1accf4abac93` | `READY_FOR_PARENT_REVIEW`, no `apply_patch` |
| slice-impl delegated | PASS | run `019ea53c-7a30-7aa0-9418-089a0a9d00d8` | `PARENT_PLAN_VERIFIED` |
| parent direct edit avoided | PASS | no parent or unassigned `apply_patch` inside the delegated implementation execution window | parent did create orchestration artifacts before `slice-impl` start |
| configured_model / hook_model / effective_model separated | PASS | agent templates, experiment artifacts, evidence ledger, and findings all preserve the distinction | `effective_model` stayed unknown |
| CLI kept separate | PASS | no CLI / `codex exec` data included in verdict | compatibility path remains separate |

## Model evidence

| Agent type | Configured model | Hook model | Effective model | Result |
| --- | --- | --- | --- | --- |
| slice-prep | gpt-5.4 | gpt-5.4 | unknown unless independently verified | PASS |
| slice-impl | gpt-5.4 | gpt-5.4 | unknown unless independently verified | PASS |

## Delegation evidence

| Slice | Prep run | Parent review | Impl run | Edit owner | Verification | Result |
| --- | --- | --- | --- | --- | --- | --- |
| SL-001 | `019ea53a-0a26-7710-b40c-1accf4abac93` | `parent-review-gate.md` authorized implementation | `019ea53c-7a30-7aa0-9418-089a0a9d00d8` | `slice-impl` | `PARENT_PLAN_VERIFIED` | PASS |

## What is resolved

- top-level TOML execution settings are loaded for both `slice-prep` and `slice-impl`
- App/Desktop Hook log now observes `gpt-5.4` for the delegated agents on the primary path
- `slice-prep` can stop at `READY_FOR_PARENT_REVIEW` without implementation
- delegated implementation attribution lands on `slice-impl`, not on the parent

## What remains unresolved

- `effective_model` is still intentionally unknown because this experiment does not independently verify billing or backend execution identity
- `slice-impl` self-report did not independently fill `Configured model` / `Configured reasoning effort`, so the parent report remains the stronger source of truth for those values
- CLI non-interactive compatibility remains outside this verdict

## Recommended next actions

- Keep the current App/Desktop path as the primary verified path for the updated 3-layer flow
- If stronger self-reporting is desired, tighten `slice-prep` / `slice-impl` instructions so they populate `Configured model` and `Configured reasoning effort` directly from the loaded agent definition when available
- Run a separate compatibility experiment for CLI only if that path needs its own acceptance criteria
