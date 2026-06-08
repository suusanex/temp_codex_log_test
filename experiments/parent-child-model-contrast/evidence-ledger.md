# Evidence Ledger

## slice-prep

| Check | Expected | Observed | Result | Evidence |
| --- | --- | --- | --- | --- |
| parent_model | gpt-5.5 | gpt-5.5 | PASS | parent `UserPromptSubmit` / `PostToolUse` for turn `019ea548-8b20-7520-b76a-7557382455d6` |
| slice-prep configured_model | gpt-5.4 | gpt-5.4 | PASS | `.codex/agents/slice-prep.toml` top-level `model` |
| slice-prep hook_model | gpt-5.4 | gpt-5.4 | PASS | Hook records for `agent_id = 019ea549-eaaa-7580-92b9-38628452dd97` |
| slice-prep did not edit | no apply_patch | 0 apply_patch records | PASS | Hook log range `2026-06-08T03:31:00Z` to `2026-06-08T03:36:00Z` filtered by prep agent id |

## slice-impl

| Check | Expected | Observed | Result | Evidence |
| --- | --- | --- | --- | --- |
| parent_model | gpt-5.5 | gpt-5.5 | PASS | parent turn `019ea548-8b20-7520-b76a-7557382455d6` |
| slice-impl configured_model | gpt-5.4 | gpt-5.4 | PASS | `.codex/agents/slice-impl.toml` top-level `model` |
| slice-impl hook_model | gpt-5.4 | gpt-5.4 | PASS | Hook records for `agent_id = 019ea54b-6bb6-7863-b13f-4876a4cc3587` |
| apply_patch attribution | agent_type = slice-impl | agent_type = slice-impl | PASS | `PostToolUse` at `2026-06-08T03:34:56Z` |
| parent/unassigned apply_patch in impl window | 0 | 0 | PASS | implementation window `2026-06-08T03:34:14Z` to `2026-06-08T03:35:36Z` |
