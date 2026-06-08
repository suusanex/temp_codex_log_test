# Slice SL-001

## Goal

Append exactly one line to `diagnostics/probe-target.txt` only during delegated implementation.

## Parent requirements covered

- Delegated implementation ownership
- Hook model observation
- Parent no-direct-edit invariant

## Parent acceptance conditions covered

- `slice-impl` performs the only implementation edit.
- Parent performs orchestration only.

## Non-goals

- No production feature work
- No test expansion
- No cross-slice behavior
