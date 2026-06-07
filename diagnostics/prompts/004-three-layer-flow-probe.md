# Prompt 004: Three Layer Flow Probe

## Purpose

Confirm how a minimal parent -> `slice-prep` -> parent review -> `slice-impl` flow is represented in Hook logs.

## Expected flow

1. Parent prepares a tiny bounded slice under `experiments/codex-subagent-model-diagnostics/probe/`.
2. Parent delegates one read-only pass to `slice-prep`.
3. Parent records a tiny review gate artifact.
4. Parent delegates one write pass to `slice-impl`.
5. Parent checks that the edited file is only `diagnostics/probe-target.txt` and that the related `apply_patch` event carries `agent_type = slice-impl`.
