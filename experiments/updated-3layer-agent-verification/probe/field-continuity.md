# Field Continuity

| Field | Source | Consumer | Status | Notes |
| --- | --- | --- | --- | --- |
| `configured_model` | agent TOML top-level fields | experiment report | Required | record from file and output |
| `hook_model` | Hook log `model` | experiment report | Required | record from Hook log only |
| `effective_model` | independent verification | experiment report | UnknownByDefault | do not infer from Hook log |
