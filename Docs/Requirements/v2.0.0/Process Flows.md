# Overview
This document describes the process flows for the Python_API library.  This includes how the following:
- How consuming solutions interact with the library
- How the library interacts with the Python interpreter
- How the library manages the execution of Python code and scripts

## Flow 1 — Library Initialization

**Purpose:** Initialize and validate the Python runtime environments supplied by the consuming application.

**Precondition:** The consuming application has supplied the complete collection of runtime definitions.

### Process

1. The consuming application calls `Initialize()` and supplies the complete runtime configuration.

2. The library accepts and validates the supplied configuration.

3. The library initiates initialization of all configured Python runtimes concurrently.
   - Each runtime is initialized independently.
   - Each runtime is validated independently.
   - A failure initializing one runtime does not prevent initialization of the others.
   - The operating system is responsible for managing resource contention between concurrent initialization processes.

4. The library waits for all runtime initialization attempts to complete and collects their results.

5. The library determines its overall initialization state:
   - **Successful:** At least one configured runtime initialized successfully.
   - **Unsuccessful:** No configured runtimes initialized successfully.

6. The library makes the successfully initialized runtimes available for subsequent execution requests. Runtimes that failed initialization remain unavailable.

### Result

The consuming application receives the overall initialization result and can subsequently submit execution requests using successfully initialized runtimes.

## Flow 2 — Execution Request, document the behavior without prescribing the unresolved implementation:
1. The consumer submits an execution request.
2. The library determines which configured environment to use:
   - If one environment is configured, it uses that environment.
   - If multiple environments are configured, it uses the environment identified by the consumer.
3. The library verifies that the selected environment is available and usable.
4. The library proceeds with execution using the supplied Python code or script and any parameters.

