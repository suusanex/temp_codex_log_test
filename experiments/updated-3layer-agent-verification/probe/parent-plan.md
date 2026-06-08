# Parent Plan

## Goal

Verify that the updated 3-layer agent setup delegates preparation and implementation correctly on the App/Desktop thread path.

## Acceptance conditions

1. `slice-prep` runs in read-only mode and stops without implementation.
2. `slice-impl` performs the only implementation edit in delegated mode.
3. Hook log model observations can be mapped to configured models without conflating effective model.

## Non-goals

- Do not validate CLI non-interactive compatibility.
- Do not modify production code or tests outside experiment artifacts.
- Do not treat transcript structure as a stable interface.
