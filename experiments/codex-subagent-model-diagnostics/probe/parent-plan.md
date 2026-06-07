# Probe Parent Plan

## Goal

Verify that a minimal delegated flow records `slice-prep`, parent review, and `slice-impl` distinctly in Hook logs.

## Bounded pass

- Prepare one tiny slice.
- Review it in parent.
- Let `slice-impl` edit only `diagnostics/probe-target.txt`.

## Non-goals

- No production code changes.
- No tests.
- No nested delegation beyond `slice-prep` and `slice-impl`.
