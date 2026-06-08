# CLI Subagent Model Override Verification

This experiment verifies whether Codex CLI interactive subagent launches honor repository custom agent runtime settings.

## Scope

- Execution path: Codex CLI interactive session
- Parent model: `gpt-5.5`
- Child agents under test:
  - `slice-prep`
  - `slice-impl`
- Child configured model: `gpt-5.4`
- Full 3-layer flow: out of scope
- App/Desktop path: out of scope
- `codex exec` / non-interactive path: out of scope

## Probe Summary

The parent explicitly requested `slice-prep` and `slice-impl` through the CLI interactive subagent mechanism. Hook logs recorded both spawned agents as `agent_type = default` with `model = gpt-5.5`.

`slice-impl` appended the allowed probe line to `diagnostics/probe-target.txt`, but the `apply_patch` hook record was attributed to `agent_type = default`, not `slice-impl`.

## Artifacts

- `run-log.md`: chronological experiment log
- `evidence-ledger.md`: checks and observed evidence
- `findings.md`: conclusion and unresolved risks
- `next-actions.md`: recommended follow-up actions
