# Runtime Contract Kernel

## Required reporting fields

| Field | Source | Rule |
| --- | --- | --- |
| `Configured model` | agent TOML top-level fields | record as configured value |
| `Hook model` | Hook log `model` | record only from Hook log |
| `Effective model` | independent verification | keep `unknown unless independently verified` unless separately proven |

## Delegation runtime rule

- The only implementation write in this experiment must be attributed to `agent_type = slice-impl`.
