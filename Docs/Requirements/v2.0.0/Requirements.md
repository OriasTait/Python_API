# Version 2.0.0
In review of the current solution, the following modifications have been identified for improving the library's
ability to support concurrent Python execution requests and multiple Python runtime environments.

# Design Principles and Constraints
This section records architectural decisions and boundaries that apply across multiple requirements. It helps
prevent future design or implementation work from contradicting decisions already made.

For example, the non-interactive execution model belongs there:
Python_API is designed for independent, non-interactive Python execution. Python code and scripts perform their
assigned operations and return results through standard output, standard error, and the process exit code. Continuous
progress reporting, interactive input, and ongoing communication between the Python process and consuming application
are outside the intended scope.

# REQ-2.0.0-001 — Isolated Execution Contexts

The library shall maintain an independent execution context for each Python execution request.

The context shall contain the information necessary to execute that request and retain its results independently
of other executions.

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
- When only one runtime is configured, omitting the identifier is permitted. It does not mean an explicitly supplied but invalid
  identifier can be ignored.

Rationale: Keep runtime versioning and distribution decisions under the control of the consuming solution, allowing the library to
support different Python versions without requiring changes to its implementation.

# REQ-2.0.0-006 — Runtime Selection Validation
The library shall validate the runtime identifier supplied with each execution request.
- If the identifier matches a configured runtime, execution may proceed using that runtime.
- If the identifier does not match a configured runtime, the request shall be rejected.
- If the identifier is omitted when multiple runtimes are configured, the request shall be rejected.
- The library shall not silently substitute another runtime.
- Rejected requests shall not launch Python or execute the submitted code.

Rationale: Ensure that Python code executes only with the runtime explicitly requested by the consuming application.

# REQ-2.0.0-007 — Individual Runtime State Management
The library shall maintain an independent initialization and execution state for each configured Python runtime.
- Each runtime shall initially be validated during library initialization.
- A runtime that passes validation shall be marked as successfully initialized.
- Before executing code or a script, the library shall verify that the selected runtime remains available and usable.
- If the selected runtime is no longer usable, its state shall change to an unsuccessful state.
- The library shall reject execution requests targeting that runtime while it is in an unsuccessful state.
- A runtime failure shall not automatically change the state of other configured runtimes or the overall library instance.

Rationale: Ensure that the library does not attempt execution using a runtime that is no longer available, while preserving the
availability of other configured runtimes.

# REQ-2.0.0-008 — Execution Resource Ownership and Cleanup
The library shall manage and release resources it creates or owns during Python execution.

The library shall not be responsible for identifying, managing, or cleaning up external resources created by the executed Python
code or script.

Rationale: Establish clear resource ownership between the library and consuming application, preventing the library from assuming
responsibility for resources outside its control.


# REQ-2.0.0-009 — Synchronous Execution and Result Retrieval
The library shall execute each Python code or script request synchronously. The execution method shall not return control to the
calling thread until the associated Python process has completed.

Upon completion, the library shall make the following execution results available to the consuming application:
- Standard output.
- Standard error.
- Exit code.
- Execution status.
The library shall support concurrent execution requests through separate calls initiated by the consuming application.

Rationale: Provide a predictable execution model in which each request completes independently and returns its results to the
consuming application.

# There are additional concerns we need to examine, including:
- Shared Environment Configuration: Initialization and management of PYTHONHOME and PYTHONPATH when multiple executions are active.
- Execution Lifecycle: How each request progresses from submission through completion or failure.
- Resource Management: Ownership, cleanup, and disposal of individual processes and their associated resources.
- Failure Isolation: Ensuring a failed execution does not unnecessarily prevent other executions from proceeding.
- Library Initialization: How the single shared instance establishes and maintains its initialized state.
- Error Handling: How the library handles errors and exceptions, including those that occur during concurrent executions.
- Process management: How does the library manage multiple active processes, including their completion and disposal?