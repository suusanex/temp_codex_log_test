# Next Actions

- Keep CLI non-interactive compatibility as a separate follow-up if needed.
- Consider tightening subagent self-report instructions so `Configured model` and `Configured reasoning effort` are echoed directly from the loaded TOML file, not left as unknown.
- If future acceptance wants a literal global `parent/unassigned apply_patch = 0`, split parent orchestration artifact creation into a pre-delegation phase with its own explicit timing boundary.
