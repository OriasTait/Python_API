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

# REQ-2.0.0-002 — Concurrent Execution
The library shall allow multiple Python execution requests to execute concurrently through a single initialized Python_API
instance.

The library shall support a dynamically sized collection of Python runtime definitions without imposing an arbitrary maximum
number of configured runtimes.

Rationale: Enable consuming applications to perform concurrent Python operations without creating and initializing a separate
library instance for each operation.

# REQ-2.0.0-003 — Independent Python Runtime Environments

The library shall support concurrent execution requests using independently configured Python runtime environments, allowing each
request to use a different Python version without affecting other executions.

Rationale: Allow consuming applications to execute Python operations using different runtime versions without requiring shared
environment configuration, runtime coordination, or inter-execution dependency management.

This addresses a different concern from the first two requirements:
1. REQ-2.0.0-001 — Execution Contexts: Isolate the information belonging to each request.
1. REQ-2.0.0-002 — Concurrent Execution: Allow multiple requests through one library instance.
1. REQ-2.0.0-003 — Independent Python Runtime Environments: Allow each request to use a different Python version without affecting
   other executions.

# REQ-2.0.0-004 — Bundled Python Runtime Discovery and Selection
The library shall identify and manage the Python runtime versions bundled with the consuming solution.

For each execution request, the library shall:
- Identify the Python versions available within the bundled runtimes.
- Determine the Python version required for the execution.
- Resolve the executable location for the selected version.

Rationale: Allow consuming applications to distribute the Python runtimes they require without requiring end users to independently
install Python or other third-party applications.

# REQ-2.0.0-005 — Runtime Configuration and Selection
The library shall support configuring multiple Python runtimes during a single initialization.

The consuming solution shall define:
- The Python runtime versions to include with the solution.
- A unique identifier for each configured runtime.
- The location of each runtime within the solution directory structure.
- Which runtime is required for each Python execution request.

During initialization, the library shall:
- Accept the runtime definitions supplied by the consuming solution.
- Validate the configured runtime locations.
- Make the validated runtimes available for subsequent execution requests.

For each execution request:
- The consuming application shall identify the configured runtime to use when multiple runtimes are available.
- When only one runtime is configured, identifying the runtime shall be optional.

Rationale: Keep runtime versioning and distribution decisions under the control of the consuming solution, allowing the library to
support different Python versions without requiring changes to its implementation.

# There are additional concerns we need to examine, including:
- Shared Environment Configuration: Initialization and management of PYTHONHOME and PYTHONPATH when multiple executions are active.
- Execution Lifecycle: How each request progresses from submission through completion or failure.
- Resource Management: Ownership, cleanup, and disposal of individual processes and their associated resources.
- Failure Isolation: Ensuring a failed execution does not unnecessarily prevent other executions from proceeding.
- Library Initialization: How the single shared instance establishes and maintains its initialized state.
- Error Handling: How the library handles errors and exceptions, including those that occur during concurrent executions.
