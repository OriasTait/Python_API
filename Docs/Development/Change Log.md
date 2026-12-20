# Version 1.1.0
## Optimizations
- Improved the handling of standard output and error streams to avoid potential deadlocks when executing Python code
- Enhanced the `Run_Script` method to support asynchronous execution, allowing for better performance and responsiveness in .NET applications

## Feature Enhancements
- Added Change Log documentation to track changes, bug fixes, and new features.

## Bug Fixes
- Fixed an issue where the `Run_Code` method could hang if the Python script produced a large amount of output, by ensuring that both standard output and error streams are read concurrently
- Resolved a problem with the `Run_Script` method where it could block the calling thread, by implementing asynchronous reading of output and error streams
- Updated the test projects to reflect code vs script execution.
- Addressed the Run_Code method to ensure that Python code passed as a string is properly formatted for command line execution, preventing errors related to unescaped characters.
- Consolidated error messages to use the same field for consistency and clarity, improving the debugging experience for developers using the API.
- Created a more generic process state property.
- Updated the error capturing to identify the source of the error.
- Updated Initialize method to check if the Python_API has already been initialized, preventing redundant initialization and potential conflicts.

# Version 1.0.0
Initial release.