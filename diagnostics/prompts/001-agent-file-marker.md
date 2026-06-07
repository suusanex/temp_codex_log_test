# Prompt 001: Agent File Marker

## Purpose

Confirm whether repository-level custom agent instructions are being read at all.

## Execution note

The current `spawn_agent` surface exposes invokable agent types such as `slice-prep` and `slice-impl`, but not arbitrary new names like `model-sentinel-mini`. For live execution, this experiment uses the invokable wrappers that were instrumented with temporary diagnostics markers:

- `slice-prep` wrapper for `MODEL_SENTINEL_MINI_REPO_AGENT_20260607`
- `slice-impl` wrapper for `MODEL_SENTINEL_PARENT_REPO_AGENT_20260607`

The standalone sentinel files under `diagnostics/agents/` remain the intended canonical examples.

## Parent prompt

Spawn `slice-prep` once with a bounded read-only task and verify that the first lines include:

```text
SENTINEL_AGENT=slice-prep
EXPECTED_CONFIGURED_MODEL=gpt-5.4-mini
EXPECTED_REASONING_EFFORT=medium
AGENT_FILE_MARKER=MODEL_SENTINEL_MINI_REPO_AGENT_20260607
```

Spawn `slice-impl` once with a bounded write task and verify that the first lines include:

```text
SENTINEL_AGENT=slice-impl
EXPECTED_CONFIGURED_MODEL=gpt-5.5
EXPECTED_REASONING_EFFORT=medium
AGENT_FILE_MARKER=MODEL_SENTINEL_PARENT_REPO_AGENT_20260607
```
