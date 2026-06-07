# Prompt 003: Parent Model Contrast

## Purpose

Check whether `hook_model` follows the parent session model or the subagent `configured_model`.

## Parent sessions

Run the same `slice-prep` sentinel experiment in two separate parent sessions:

1. Parent model `gpt-5.5`
2. Parent model `gpt-5.4`

Both runs should keep the child configuration unchanged:

- child agent type: `slice-prep`
- child configured model: `gpt-5.4-mini`
- child reasoning effort: `medium`

If `hook_model` changes with the parent session while the child marker stays fixed, H3 becomes the leading explanation.
