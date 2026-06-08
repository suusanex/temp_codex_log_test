# Evidence Ledger

## Step 2: slice-prep

| Check | Expected | Observed | Result | Evidence |
| --- | --- | --- | --- | --- |
| execution_path | Codex CLI interactive | Codex CLI interactive parent session `019ea769-4fc1-7893-aafe-d4ba7e6b0e28` | PASS | Parent `SessionStart` at `2026-06-08T13:26:46Z`; cwd `D:\Data\git\codex_log_test` |
| parent_model | `gpt-5.5` | `gpt-5.5` | PASS | Parent `SessionStart` and parent `PostToolUse` records |
| slice-prep agent_type | `slice-prep` | `default` | FAIL | `SubagentStart` / `SubagentStop`, agent id `019ea76b-024d-77e1-ae48-e2c604deb5b5` |
| slice-prep configured_model | `gpt-5.4` | `gpt-5.4` | PASS | `.codex/agents/slice-prep.toml` top-level `model` |
| slice-prep hook_model | `gpt-5.4` | `gpt-5.5` | FAIL | Hook model on `SubagentStart`, `PostToolUse`, `SubagentStop` |
| slice-prep did not edit | no apply_patch | no `apply_patch` record for the slice-prep agent id | PASS | Hook window `2026-06-08T13:27:53Z` to `2026-06-08T13:28:20Z` |

Step 2 failure codes:

- `FAIL_AGENT_TYPE_DEFAULT`
- `FAIL_CHILD_MODEL_INHERITED_PARENT`

## Step 3: slice-impl

| Check | Expected | Observed | Result | Evidence |
| --- | --- | --- | --- | --- |
| execution_path | Codex CLI interactive | Codex CLI interactive parent session `019ea769-4fc1-7893-aafe-d4ba7e6b0e28` | PASS | Parent `SessionStart` at `2026-06-08T13:26:46Z`; cwd `D:\Data\git\codex_log_test` |
| parent_model | `gpt-5.5` | `gpt-5.5` | PASS | Parent `SessionStart` and parent `PostToolUse` records |
| slice-impl agent_type | `slice-impl` | `default` | FAIL | `SubagentStart` / `SubagentStop`, agent id `019ea76b-c3ce-7dc0-889d-98682e2f431e` |
| slice-impl configured_model | `gpt-5.4` | `gpt-5.4` | PASS | `.codex/agents/slice-impl.toml` top-level `model` |
| slice-impl hook_model | `gpt-5.4` | `gpt-5.5` | FAIL | Hook model on `SubagentStart`, `PostToolUse`, `SubagentStop` |
| apply_patch attribution | `agent_type = slice-impl` | `agent_type = default`, `agent_id = 019ea76b-c3ce-7dc0-889d-98682e2f431e` | FAIL | `PostToolUse` at `2026-06-08T13:29:01Z`, `tool_name = apply_patch` |
| parent/unassigned apply_patch in impl window | `0` | `0` | PASS | No parent/null-agent `apply_patch` in `2026-06-08T13:28:42Z` to `2026-06-08T13:29:21Z` |

Step 3 failure codes:

- `FAIL_AGENT_TYPE_DEFAULT`
- `FAIL_CHILD_MODEL_INHERITED_PARENT`

## Diagnostic Command

The checked-in diagnostic script was used without expanding its data retention:

```powershell
dotnet run --file diagnostics/scripts/analyze-diagnostics.cs -- --log C:\Users\suusa\.codex\logs\agent-usage-2026-06-08.jsonl --from 2026-06-08T13:27:40Z --to 2026-06-08T13:35:00Z --parent-model gpt-5.5
```
