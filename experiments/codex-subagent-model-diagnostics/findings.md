# Findings

## Summary

- Most likely cause: the original `slice-prep` / `slice-impl` files did not contain actual top-level `model` / `model_reasoning_effort` settings; they only mentioned a recommended model in prose inside `developer_instructions`.
- Confidence: medium-high
- Evidence:
  - before instrumentation, both invokable agent files exposed only `name`, `description`, and `developer_instructions`
  - after adding real TOML fields, desktop-thread Hook records changed to the expected child models
  - `slice-prep` desktop-thread run returned the repository marker and logged `hook_model = gpt-5.4-mini`
  - `slice-impl` desktop-thread run logged `hook_model = gpt-5.5` and attributed `apply_patch` to `agent_type = slice-impl`

## Hypothesis matrix

| Hypothesis | Status | Evidence | Remaining uncertainty |
| --- | --- | --- | --- |
| H1 custom agent file not loaded | Rejected | `slice-prep` returned `MODEL_SENTINEL_MINI_REPO_AGENT_20260607`; `slice-impl` returned `MODEL_SENTINEL_PARENT_REPO_AGENT_20260607` | None for desktop-thread path |
| H2 model ignored or overridden | Rejected for explicit top-level fields | Desktop-thread Hook records matched `gpt-5.4-mini` for `slice-prep` and `gpt-5.5` for `slice-impl` after adding real TOML fields | Does not prove what would happen with `model = "gpt-5.4"` under the user migration notice |
| H3 hook model is parent/active model | Rejected as a general explanation | Parent turn model was `gpt-5.4`, while `slice-prep` Hook records were `gpt-5.4-mini` throughout the child run | CLI path was not equivalent |
| H4 model unavailable/fallback | Unknown | User config contains `[notice.model_migrations] "gpt-5.4" = "gpt-5.5"` | We did not run an invokable child with explicit top-level `model = "gpt-5.4"` after instrumentation |
| H5 user/repo agent conflict | Rejected | `C:\Users\suusa\.codex\agents` was absent and repo markers were observed | None from current evidence |
| H6 App/CLI behavior differs | Unknown with supporting evidence | `codex exec -m gpt-5.5` produced a child `agent_type = default`, so CLI-path natural-language delegation did not reproduce `slice-prep` | Need a deterministic CLI path that forces `agent_type = slice-prep` |

## Evidence

- Relevant log time range:
  - `2026-06-07T13:25:00Z` to `2026-06-07T13:25:40Z` for desktop-thread `slice-prep`
  - `2026-06-07T13:29:10Z` to `2026-06-07T13:30:05Z` for desktop-thread `slice-impl`
  - `2026-06-07T13:27:14Z` to `2026-06-07T13:28:21Z` for CLI child-session comparison
- Relevant session_id:
  - desktop-thread parent: `019ea234-858b-7181-a612-da8b58cb1cb9`
  - CLI parent: `019ea244-10a4-7170-9133-16f3f0bbf6d8`
- Relevant agent_id:
  - desktop-thread `slice-prep`: `019ea242-032d-72b0-b3c4-53a0f4b32073`
  - desktop-thread `slice-impl`: `019ea245-dc08-7143-9a42-8d1f7379c810`
  - CLI child: `019ea244-71a8-71b2-aa82-df9fcb731328`
- Markers observed:
  - `MODEL_SENTINEL_MINI_REPO_AGENT_20260607`
  - `MODEL_SENTINEL_PARENT_REPO_AGENT_20260607`
- Hook model values:
  - desktop-thread `slice-prep`: `gpt-5.4-mini`
  - desktop-thread `slice-impl`: `gpt-5.5`
  - CLI child: `gpt-5.5`
- Configured model values:
  - instrumented `slice-prep`: `gpt-5.4-mini`
  - instrumented `slice-impl`: `gpt-5.5`
- Parent model values:
  - desktop-thread parent turn: `gpt-5.4`
  - CLI parent session: `gpt-5.5`

## What we can conclude

- Desktop-thread Hook `model` is capable of reflecting the child custom agent model, not just the parent model.
- Repository-level custom agent files are being read in the desktop-thread path.
- The current live issue is best explained by missing real top-level model fields on the original invokable custom agent files, not by Hook lying about the child model.

## What we cannot conclude

- Whether an explicit invokable child `model = "gpt-5.4"` would be migrated to `gpt-5.5` because of the user-level migration notice.
- Whether App and CLI load the same custom agent type deterministically when the CLI is driven only by natural-language instructions.

## Recommended fix

1. Put actual top-level TOML fields on invokable custom agents:
   - `model = "..."`
   - `model_reasoning_effort = "..."`
   - `sandbox_mode = "..."`
2. Do not rely on prose such as `推奨実行境界` inside `developer_instructions` as if it were executable configuration.
3. If the intended model is `gpt-5.4`, verify whether the user-level migration notice should be removed, changed, or left in place with an explicit acceptance that `gpt-5.5` will be selected.

## Recommended logger changes

- Persist `agent_transcript_path` directly, not just its key presence via `raw_payload_keys`.
- Persist a short `last_assistant_message_preview` so marker-based diagnostics do not depend on transcript scraping.
- Align the checked-in logger source with the dated runtime log naming, or at least document that the live runtime writes `agent-usage-YYYY-MM-DD.jsonl`.

## Recommended next experiment

Run a second invokable desktop-thread custom agent after changing only `model = "gpt-5.4"` on one wrapper, then compare whether Hook records show `gpt-5.4` or `gpt-5.5` under the existing user migration notice.
