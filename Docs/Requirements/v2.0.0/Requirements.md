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

Each Python execution request shall use its own Python runtime environment-variable configuration. Environment variables required
to locate and configure a Python runtime, including PYTHONHOME and PYTHONPATH, shall be supplied specifically to the associated
Python process. These variables shall not be modified or shared through the library's process-wide environment.

Changes to one execution's environment-variable configuration shall not affect other active or subsequent executions.
- The consuming application shall supply the environment-variable configuration for each Python execution request.
- Python_API shall apply the supplied configuration exclusively to the Python process associated with that execution request.

Rationale: Allow consuming applications to execute Python operations using different runtime versions without requiring shared
environment configuration, runtime coordination, or inter-execution dependency management.

This addresses a different concern from the first two requirements:
1. REQ-2.0.0-001 — Execution Contexts: Isolate the information belonging to each request.
1. REQ-2.0.0-002 — Concurrent Execution: Allow multiple requests through one library instance.
1. REQ-2.0.0-003 — Independent Python Runtime Environments: Allow each request to use a different Python version without affecting
   other executions.

# REQ-004 – Bundled Runtime Environment Discovery

Python_API must be able to locate the configured Python runtime environments and determine whether each environment's Python
executable can be launched. Python_API must not select or require a particular Python version. The consuming application is
responsible for selecting the runtime environment for each execution request.

Rationale: Allow consuming applications to distribute the Python runtimes they require without requiring end users to independently
install Python or other third-party applications.

# REQ-2.0.0-005 — Runtime Configuration and Selection

The consuming application must provide Python_API with the configuration for each Python runtime environment, including a unique
identifier and the location of the environment. The consuming application must specify the runtime identifier to use for each
execution request.

Python_API must accept the complete runtime configuration, validate the configured locations, and make the available environments
accessible for execution. Python_API must not select an environment based on its Python version.

The consuming solution shall define:
- The Python runtime versions to include with the solution.
- A unique identifier for each configured runtime.
- The location of each runtime within the solution directory structure.
- Which runtime is required for each Python execution request.

During initialization, the library shall:
- Accept the complete collection of runtime definitions supplied by the consuming solution.
- Validate the configured runtime locations.
- Make the validated runtimes available for subsequent execution requests.
- Replace any previously initialized runtime configuration with the newly supplied configuration.

Each initialization call shall define the complete desired runtime configuration. The consuming solution may configure a
different number of runtimes during subsequent initialization calls.

For each execution request, the consuming application shall identify the configured runtime to use.

Rationale: Keep runtime versioning and distribution decisions under the control of the consuming solution, allowing
the library to support different Python versions without requiring changes to its implementation.


# REQ-2.0.0-006 — Runtime Selection Validation

Every execution request must include an explicit runtime identifier, even when only one runtime environment is configured.

Python_API must resolve the supplied identifier to the corresponding configured runtime environment and verify that the
environment was successfully initialized before launching an execution.

If the identifier is unknown or the corresponding environment is unsuccessful, Python_API must reject the request. It must not
select or substitute another runtime environment.
- The runtime identifier shall always be explicitly supplied, even when only one runtime is configured.
- If the identifier matches a successfully initialized runtime, execution may proceed using that runtime.
- If the identifier does not match a configured runtime, the request shall be rejected.
- If the identifier matches a configured runtime that was not successfully initialized, the request shall be rejected.
- The library shall not silently substitute another runtime.
- Rejected requests shall not launch Python or execute the submitted code.

Rationale: Ensure that Python code executes only with the runtime explicitly requested by the consuming application and that the
requested runtime is available.

# REQ-2.0.0-007 — Individual Runtime State Management

The library shall maintain an independent initialization and execution state for each configured Python runtime.

- Each runtime shall initially be validated during library initialization.
- A runtime that passes validation shall be marked as successfully initialized.
- Before executing code or a script, the library shall verify that the selected runtime remains available and usable.
- A Python code or script execution error shall be reported as a failure of the associated execution request and shall not, by
  itself, change the runtime's state from successfully initialized.
- A process-management error encountered while managing a Python process shall change the associated runtime's state to
  unsuccessful.
- If a runtime is determined to be no longer available or usable, its state shall change to unsuccessful.
- The library shall reject execution requests targeting a runtime in an unsuccessful state.
- A runtime state change shall not automatically change the state of other configured runtimes.

Rationale: Ensure that the library does not attempt execution using a runtime that is no longer available, while preserving the
availability of other configured runtimes.

# REQ-2.0.0-008 — Execution Resource Ownership and Cleanup
The library shall manage and release resources it creates or owns during Python execution.

The library shall not be responsible for identifying, managing, or cleaning up external resources created by the executed Python
code or script.

Rationale: Establish clear resource ownership between the library and consuming application, preventing the library from assuming
responsibility for resources outside its control.

# REQ-2.0.0-009 — Synchronous Execution and Result Retrieval
The library shall execute each Python code or script request synchronously. The execution method shall not return control to the calling
thread until the associated Python process has completed.

Upon completion, the execution method shall return the results associated with that specific execution to the consuming application,
including:
- Standard output.
- Standard error.
- Exit code.
- Execution status.

The results returned by an execution method shall remain independent of all other execution requests.

The library shall support concurrent execution requests through separate calls initiated by the consuming application.

Rationale: Provide a predictable execution model in which each request completes independently and returns its own results to the
consuming application, allowing the application to associate those results with its corresponding task.

# REQ-2.0.0-010 — Execution Failure Isolation

The library shall isolate failures so that a failure affecting one execution request or Python runtime does not prevent unrelated
executions using other usable runtimes from proceeding.

- The overall library shall remain initialized while at least one configured Python runtime remains usable.
- When all configured Python runtimes become unavailable, the overall library state shall change to an unsuccessful state.
- When an execution request targets an unavailable runtime, the error information shall identify the requested runtime as unavailable.
- When all configured runtimes are unavailable, the error information shall additionally indicate that no configured Python
  runtime remains usable.

Rationale: Preserve independent execution while ensuring that the overall library availability is accurately represented to the
consuming application.

# REQ-2.0.0-011 — Independent Runtime Initialization
The library shall initialize and validate each configured Python runtime independently.
- Each configured runtime shall maintain its own initialization state.
- A runtime that passes validation shall be marked as successfully initialized.
- A runtime that fails validation shall be marked as unsuccessful.
- Failure to initialize one runtime shall not prevent other configured runtimes from initializing successfully.
- The overall library shall initialize successfully if at least one configured runtime is successfully initialized.
- If no configured runtimes initialize successfully, the overall library shall enter an unsuccessful state.

Rationale: Allow consuming applications to bundle multiple Python runtimes without requiring every configured runtime to be
available for the library to operate.

# REQ-2.0.0-012 — Runtime Configuration Immutability
The library shall require reinitialization to apply changes to its configured Python runtimes.

This includes:
- Adding a runtime.
- Removing a runtime.
- Changing a runtime's location.
- Refreshing or revalidating existing runtime configurations.
Runtime configuration changes shall not be applied dynamically to an initialized library instance.

Rationale: Maintain predictable runtime configuration and prevent changes to available environments while the library is
managing executions.

# REQ-2.0.0-013 — Python Runtime Execution Validation
During initialization, the library shall validate each configured Python runtime by:
- Confirming the configured executable can be located.
- Attempting to launch the executable.
- Verifying that the executable starts successfully.
- Verifying that the executable reports its Python version information.
A runtime that fails any of these validation steps shall be marked as unsuccessful and shall not be used for execution.

Rationale: Ensure that configured Python runtimes are operational, rather than relying solely on the existence of their executable
files.

# REQ-2.0.0-014 — Reinitialization and Active Executions

The library shall support reinitialization to replace its existing runtime configuration.

Reinitialization shall:
- Accept the complete collection of runtime definitions supplied by the consuming solution.
- Wait until all active Python executions have completed before replacing the existing runtime configuration.
- Allow active executions to complete using the runtime configuration assigned when they began.
- Release the existing runtime configuration before initializing the replacement configuration.
- Initialize and validate the runtime definitions supplied by the most recent reinitialization request.

If multiple reinitialization requests are received while the library is waiting for active executions to complete:
- Only the most recent request shall be retained for initialization.
- Earlier pending requests shall be superseded and shall not be initialized.
- The most recent request shall replace the complete runtime configuration; configurations shall not be merged.
- Each reinitialization request shall contain the complete desired runtime configuration, including all changes the consuming
  application intends to apply.
- The consuming application shall ensure that the most recent request includes changes from any earlier superseded requests
  that it still intends to retain.
- The library shall not merge changes from superseded reinitialization requests into the most recent request.

Only one runtime configuration shall be initialized and maintained by the library at a time.

Rationale: Preserve active executions while preventing multiple runtime configurations from accumulating in memory. Allow consuming
applications to replace their runtime configuration without requiring incremental configuration changes.

# REQ-2.0.0-015 — Public Execution Interface

The library shall expose separate public methods for executing inline Python code and Python script files.

- Run_Code() shall accept and execute Python code supplied by the consuming application.
- Run_Script() shall accept and execute a Python script identified by its file path.
- Run_Script() shall support optional arguments passed to the Python script.
- Both methods shall use the same underlying execution infrastructure and execution management.

# Requirements and decisions still to capture
1. Public execution API
The following decisions were established but are not explicitly documented in the requirements:
- Keep separate public methods: Run_Code() for inline Python code and Run_Script() for executing a script file.
- Run_Script() supports optional script arguments.
- The two methods use the same underlying execution infrastructure.
This belongs in a requirement defining the library's execution interface.

1. Execution-specific environment configuration
REQ-003 establishes environment-variable isolation, but it does not fully specify the configuration contract.

We established that:
- The consuming application supplies the environment-variable configuration for each execution.
- Variables such as PYTHONHOME and PYTHONPATH are applied to the associated Python process.
- The configuration must not modify the environment of the library or other executions.
The requirement should explicitly cover who supplies the configuration and how it is associated with an execution request.
3. Centralized process management
This was one of the architectural discoveries behind the v2.0.0 redesign.

The current requirements address individual execution contexts, process information, and resource cleanup. However, they do not
explicitly establish the responsibility for centrally managing and tracking the Python processes created by concurrent executions.

I believe this still needs a requirement, particularly because process management interacts with execution isolation, concurrency,
and reinitialization.

1. Execution lifecycle ownership
We established that:
- The consuming application manages its asynchronous tasks.
- Python_API executes synchronously within each call.
- The consuming application owns cancellation and decisions to stop its tasks.
- Python_API does not provide a separate execution-cancellation or termination mechanism.
This ownership boundary should be documented so future development does not inadvertently expand the library's responsibilities.

1. Execution requests during reinitialization
One behavior remains unresolved:
When reinitialization has been requested but is waiting for active executions to finish, what happens if the consuming application
submits another execution request?

We have established what happens to existing executions and competing reinitialization requests. We have not established whether new
execution requests are held, rejected, or handled another way.
Already captured
I would not create additional requirements for these subjects because they are already addressed:
- Isolated execution contexts.
- Concurrent execution through one library instance.
- Multiple independent Python runtime environments.
- Explicit runtime identifiers and validation.
- Independent runtime initialization and partial success.
- Python execution errors versus process-management errors.
- Runtime state and failure isolation.
- Resource ownership and cleanup.
- Synchronous execution and result retrieval.
- Runtime configuration immutability.
- Active executions retaining their assigned configuration.
- Complete replacement during reinitialization.
- Most recent reinitialization request taking precedence.

From OpenAI:
My recommendation: These five items should be reviewed and captured before we declare the v2.0.0 requirements documentation complete. I
would address them individually, starting with the public execution API, without turning this into an implementation plan or expanding
the scope beyond the decisions we've actually made.
