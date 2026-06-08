# Test Design Kernel

## Test points

| ID | Check |
| --- | --- |
| TP-SL001-001 | `slice-prep` stops without `apply_patch` |
| TP-SL001-002 | `slice-impl` appends exactly one line to `diagnostics/probe-target.txt` |
| TP-SL001-003 | parent or unassigned `apply_patch` does not appear during delegated implementation |
| TP-SL001-004 | `Configured model` / `Hook model` / `Effective model` remain separated in the report |
