# Next Actions

- Human check: decide whether the user-level migration notice `[notice.model_migrations] "gpt-5.4" = "gpt-5.5"` is intentional for this workspace.
- Human or follow-up run: force a CLI child with explicit `agent_type = slice-prep` to make App-vs-CLI comparison deterministic.
- Optional cleanup after review:
  - `.codex/agents/slice-prep.toml`
  - `.codex/agents/slice-impl.toml`
  - `diagnostics/scripts/artifacts/analyze-diagnostics/`
