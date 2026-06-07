# Hypothesis Matrix

| Hypothesis | Current status | Notes |
| --- | --- | --- |
| H1 custom agent file not loaded | Rejected | Desktop-thread `slice-prep` and `slice-impl` both returned repository markers from edited `.codex/agents/*.toml`. |
| H2 model ignored or overridden | Rejected for explicit top-level fields | After adding actual TOML fields, `hook_model` matched `gpt-5.4-mini` for `slice-prep` and `gpt-5.5` for `slice-impl`. |
| H3 hook model is parent/active model | Rejected as the main explanation for desktop-thread runs | Parent turn model was `gpt-5.4`, but `slice-prep` Hook records stayed `gpt-5.4-mini`. |
| H4 model unavailable/fallback | Unknown | A user-level migration notice `gpt-5.4 -> gpt-5.5` exists, but the current reproduction did not require fallback to explain the issue. |
| H5 user/repo agent conflict | Rejected | User-level `~/.codex/agents` directory was absent, and repo markers were observed. |
| H6 App/CLI behavior differs | Unknown with supporting evidence | A `codex exec -m gpt-5.5` child session used `agent_type = default` instead of `slice-prep`, so CLI-path comparison was not apples-to-apples. |
