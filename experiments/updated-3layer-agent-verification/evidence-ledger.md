# Evidence Ledger

## Model evidence

| Check | Expected | Observed | Result | Evidence |
| --- | --- | --- | --- | --- |
| configured_model | gpt-5.4 | `slice-prep` TOML top-level `model = "gpt-5.4"` | PASS | `.codex/agents/slice-prep.toml` preflight read |
| hook_model | gpt-5.4 | `gpt-5.4` on `SubagentStart`, `PostToolUse`, `SubagentStop` | PASS | Hook log records for `agent_id = 019ea53a-0a26-7710-b40c-1accf4abac93` |
| effective_model | unknown unless independently verified | `unknown unless independently verified` | PASS | preserved as unknown in subagent output and final ledger |
| notice.model_migrations absent | absent | absent | PASS | user-level config preflight check |

## Delegation evidence

| Phase | Expected agent type | Configured model | Hook model | Edit owner | apply_patch attribution | Result |
| --- | --- | --- | --- | --- | --- | --- |
| prep | slice-prep | gpt-5.4 | gpt-5.4 | none | none | PASS |
| implementation | slice-impl | gpt-5.4 | gpt-5.4 | slice-impl | `agent_type = slice-impl` on `diagnostics/probe-target.txt` | PASS |
| parent | parent | gpt-5.4 | gpt-5.4 | orchestration only | none inside delegated implementation window | PASS |
