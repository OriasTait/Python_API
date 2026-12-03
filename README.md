# Overview
This solution demonstrates embedding a Python runtime as part of the solution and invoking Python
scripts from managed C#.  This provides the ability to ship a Python runtime with the application
and invoke scripts without requiring a separate Python installation on the target machine.

The Python_API library assumes that the Python runtime is located in the root of the application
directory in a folder named `Python`.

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
file to point to the correct version.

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