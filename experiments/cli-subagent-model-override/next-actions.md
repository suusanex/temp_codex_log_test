# Next Actions

## Recommended

1. Identify the canonical Codex CLI interactive syntax or tool path for launching a repository custom agent by name.
2. Rerun only this minimal probe after confirming that launch path should load `.codex/agents/<name>.toml`.
3. Keep `effective_model` as `unknown` unless an independent verification mechanism becomes available.
4. Preserve the existing `slice-prep` and `slice-impl` production agent definitions until a CLI-specific invocation or runtime issue is isolated.

## Do Not Do Yet

- Do not change `.codex/agents/slice-prep.toml`.
- Do not change `.codex/agents/slice-impl.toml`.
- Do not widen this into a full 3-layer experiment.
- Do not rely on subagent self-reported metadata when Hook attribution disagrees.

## Candidate Investigation Questions

- Does Codex CLI interactive expose a slash command or explicit selector for repository custom agents?
- Does the multi-agent spawn path intentionally create only `default` agents in CLI interactive sessions?
- Should `spawn_agent` accept or infer repository custom agent type, or is another mechanism required?
