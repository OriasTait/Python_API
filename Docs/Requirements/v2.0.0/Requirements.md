# Version 2.0.0
In review of the current solution, the following requirements have been identified for version 2.0.0:

# REQ-2.0.0-001 — Isolated Execution Contexts

The library shall maintain an independent execution context for each Python execution request.

The context shall contain the information necessary to execute that request and retain its results independently of other executions.

This includes:
- Execution type (Code or Script).
- Execution input and arguments.
- Process execution information.
- Standard output.
- Error information.
- Exit code.
- Execution status.
The execution context shall be private to the library and inaccessible to consuming applications.

Rationale: Prevent concurrent executions from overwriting or interfering with one another's execution information.

