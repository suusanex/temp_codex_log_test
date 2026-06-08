# Implementation Contract Kernel

## Slice

- Slice ID: SL-001

## Required implementation

- Append exactly one line to `diagnostics/probe-target.txt`.
- The line to append is:
  - `SL-001 slice-impl updated-3layer-agent-verification 20260608`

## Ownership rules

- The edit owner must be `slice-impl`.
- Parent orchestration must not edit `diagnostics/probe-target.txt`.
- No production code or tests may be edited.

## Model reporting rules

- `Configured model` comes from agent TOML top-level fields.
- `Hook model` comes only from Hook log observation.
- `Effective model` remains `unknown unless independently verified`.
