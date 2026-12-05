# Overview
This solution demonstrates embedding a Python runtime as part of the solution and invoking Python
scripts from managed C#.  This provides the ability to ship a Python runtime with the application
and invoke scripts without requiring a separate Python installation on the target machine.

The Python_API library assumes that the Python runtime is located in the root of the application
directory in a folder named `Python`.

# Projects - Libraries
## ./SRC/Python_API_NET
This project contains the methods for invoking Python scripts from C#, providing an Application
Programming Interface (API) for Python script execution.  This is compiled against .NET 10 and
can be referenced by other .NET projects.

This creates the class library Python_API.

## ./SRC/Python_API_NET_Standard
This project contains the methods for invoking Python scripts from C#, providing an Application
Programming Interface (API) for Python script execution.  This is compiled against .NET
Standard 2.1 and can be referenced by other .NET standard projects.

This creates the class library Python_API.

# Projects - Shared
## ./SRC/Shared/Python_API
This project contains the shared methods for invoking Python scripts from C#, providing a single
source for the code used in the other projects.

# Projects - Testing
Because the Python_API library assumes that the Python runtime is located in the root of the
application directory in a folder named `Python`, each project ensures that the Python runtime
is copied to the output directory during the build process.  This is done by including the
following in the project file:
```xml
	<ItemGroup>
		<!-- Copy Python executable from ./Builds directory to output directory -->
		<None Include="..\..\Builds\Python\3.13.7\**\*">
			<Link>Python\%(RecursiveDir)%(Filename)%(Extension)</Link>
			<CopyToOutputDirectory>PreserveNewest</CopyToOutputDirectory>
			<TargetPath>Python\%(RecursiveDir)%(Filename)%(Extension)</TargetPath>
		</None>
	</ItemGroup>
```

If you are using a different version of Python, you will need to update the path in the project
file to point to the correct version/location.

The same concept is used to copy the Python scripts to the output directory during the build process.
This is done by including the following in the project file:
```xml
	<ItemGroup>
		<!-- Copy Python scripts from ./Scripts/Python directory to output directory -->
		<None Include="..\..\Scripts\Python\**\*">
			<Link>Scripts\Python\%(RecursiveDir)%(Filename)%(Extension)</Link>
			<CopyToOutputDirectory>PreserveNewest</CopyToOutputDirectory>
			<TargetPath>Scripts\Python\%(RecursiveDir)%(Filename)%(Extension)</TargetPath>
		</None>
	</ItemGroup>
```

**NOTES**
1. The Python_API library is built to work with Python 3.13.7, but it will work with other versions
   of Python.

## ./Tests/Python_API NET
This project tests the Python script invocation methods in a .NET environment.

## ./Tests/Python_API NET Standard
This project tests the Python script invocation methods in a .NET Standard environment.

# Methods
## Initialize
This method initializes the Python environment by setting the necessary environment variables and
verifying that the Python executable exists in the expected location. It returns the status of the
initialization process, which can be one of the following:
- `Uninitialized`: The Python environment has not been initialized.
- `Initialized`: The Python environment was successfully initialized.
- `Error`: There was an error initializing the Python environment.

## Example
```csharp
using Orias_Python_API;

Python_API My_Python = new();
My_Python.Initialize();

if (My_Python.Python_State == "Initialized")
{
    Console.WriteLine("Python environment initialized successfully.");
}
else
{
    Console.WriteLine($"Python State: {My_Python.Python_State}");
    Console.WriteLine($"Python Error Message: {My_Python.Error_Message}");
}
```

## Run_Code
This method executes Python code passed as a string to the Python interpreter for execution.

## Example
```csharp
using Orias_Python_API;

Python_API My_Python = new();
My_Python.Initialize();

string My_Python_Code = @"
import sys
print(sys.version)
print('Hello from Python Code!')
";

My_Python.Run_Code(My_Python_Code);
if (My_Python.Python_Exit_Code == 0)
{
    Console.WriteLine($"Python script output:\n{My_Python.Python_Script_Output}");
}
else
{
    Console.WriteLine($"Error running script:\n{My_Python.Python_Process_Error}");
}
Console.WriteLine($"Python exit code: {My_Python.Python_Exit_Code}"); // Display the exit code of the last executed Python script
Console.WriteLine(); // Add a blank line for better readability
```

## Run_Script
This method executes a Python script located in the `Scripts/Python` directory of the application.
It takes the name of the script file as an argument and returns the output of the script
execution.

## Example
```csharp
using Orias_Python_API;

Python_API My_Python = new();
My_Python.Initialize();

My_Python.Run_Script("Scripts\\Python\\Python_Script.py");
if (My_Python.Python_Exit_Code == 0)
{
    Console.WriteLine($"Python script output:\n{My_Python.Python_Script_Output}");
}
else
{
    Console.WriteLine($"Error running script:\n{My_Python.Python_Process_Error}");
}
Console.WriteLine($"Python exit code: {My_Python.Python_Exit_Code}");
```
