# Overview
This document describes the process flows for the Python_API library.  This includes how the following:
- How consuming solutions interact with the library
- How the library interacts with the Python interpreter
- How the library manages the execution of Python code and scripts

```mermaid
flowchart TD
  %% The consuming application interacts with the library through the public API
  A["Consuming Application"] --> B["Python_API Library"]

  %% The library interacts with the Python interpreter to execute code and scripts
  B --> C["Python Interpreter"]

  %% The library executes the Python code or scripts using the Python interpreter
  C --> D["Execution of Python Code <br/> or Scripts"]

  %% The library provides the results of execution back to the consuming application
  D --> E["Execution Results"]
```

## Flow 1 — Library Initialization

**Purpose:** Initialize and validate the Python runtime environments supplied by the consuming application.

**Precondition:** The consuming application has supplied the complete collection of runtime definitions.

```mermaid
flowchart TD
  %% The Call to Initialize() is made by the consuming application
  A["Call Initialize()"] --> B{Validate Configuration}

  %% The library validates the supplied configuration
  B -->|Valid| C[Initialize Runtime <br/> Environments]
  B -->|Invalid| D[Obtain error information]

  %% The library initializes all configured runtimes concurrently
  C --> E{Runtime initialization results}
  E -->|At least one successful| F[Make successful </br> runtimes available]
  E -->|All failed| G[Make failed runtimes </br> unavailable]

  %% Return the overall initialization result to the consuming application
  D --> H["Return overall initialization result to consumer"]
  F --> H["Return overall initialization result to consumer"]
  G --> H["Return overall initialization result to consumer"]
```

### Process

1. Call Initialize(): The consuming application calls `Initialize()` and supplies the complete runtime configuration.

2. Validate Configuration: The library accepts and validates the supplied configuration.
Each configured environment is validated independently. Validation of one environment must not depend on, or be prevented by, the
validation outcome of another environment. Each environment follows its own validation path and maintains its own validation
results.

   - Location of Environment
     - The configured location identifies the Python executable and associated resources.
     - The library resolves each location to its actual path.
     - Relative and absolute paths are both permitted.
     - No two configured environments may resolve to the same location.

   - Validation of the environment
     - The executable can be launched.
     - A basic script or code can execute successfully.

   - Validation Results
     - The provided configuration is retained for each environment.
     - The validation outcome is obtained and retained for each environment.
     - Full error information is obtained and retained for environments that fail validation.
     - Validation results are collected internally and are not returned to the consumer at this stage.

Validation Outcomes:
- Successful: The environment proceeds to runtime initialization.
- Failure: The environment's error information is obtained and retained.

Both outcomes may occur during the same configuration request when multiple environments are supplied. A failure in one environment
does not prevent another environment from proceeding through successful validation.

3. Initialize Runtime Environments: The library initiates initialization of all configured Python runtimes concurrently.
   - Each runtime is initialized independently.
   - Its validated, resolved location is stored in memory.
   - That stored location is used for subsequent execution requests.
   - No additional environment validation is performed.
   - The operating system is responsible for managing resource contention between concurrent initialization processes.

---

4. The library waits for all runtime initialization attempts to complete and collects their results.

5. The library determines its overall initialization state:
   - **Successful:** At least one configured runtime initialized successfully.
   - **Unsuccessful:** No configured runtimes initialized successfully.

6. The library makes the successfully initialized runtimes available for subsequent execution requests. Runtimes that failed initialization remain unavailable.

### Result

The consuming application receives the overall initialization result and can subsequently submit execution requests using successfully initialized runtimes.

## Flow 2 — Execution Request, document the behavior without prescribing the unresolved implementation

```mermaid
flowchart TD
  %% The Call to Execute() is made by the consuming application
  A["Run_Code()"] --> C{Determine which </br> environment to use}
  B["Run_Script()"] --> C{Determine which </br> environment to use}

  %% The library determines which configured environment to use
  C -->|One environment configured| D[Use that environment]
  C -->|Multiple environments configured| E[Use environment identified by consumer]

  %% The library verifies that the selected environment is available and usable
  D --> F{Verify selected environment availability}
  E --> F{Verify selected environment availability}

  %% The library proceeds with execution using the supplied Python code or script and any parameters
  F --> G["Proceed with execution"]
  F --> H["Unavailable or unusable"]

  %% Return execution result </br> to consumer
  G --> I["Return execution result </br> to consumer"]
  H --> I["Return error information </br> to consumer"]
```

### Process

1. The consumer submits an execution request.
2. The library determines which configured environment to use:
   - If one environment is configured, it uses that environment.
   - If multiple environments are configured, it uses the environment identified by the consumer.
3. The library verifies that the selected environment is available and usable.
4. The library proceeds with execution using the supplied Python code or script and any parameters.

### Result

The consumer receives the execution result or error information, depending on the outcome of the execution request.
