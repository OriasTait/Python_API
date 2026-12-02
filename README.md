# Overview
This solution demonstrates embedding a Python runtime as part of the solution and invoking Python
scripts from managed C#.  This provides the ability to ship a Python runtime with the application
and invoke scripts without requiring a separate Python installation on the target machine.

The Python_API library assumes that the Python runtime is located in the root of the application
directory in a folder named `Python`.

# Projects - Testing
Because the Python_API library assumes that the Python runtime is located in the root of the
application directory in a folder named `Python`, each project ensures that the Python runtime
is copied to the output directory during the build process.  This is done by including the following in the project file:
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

## ./Tests/Python_API NET
This project tests the Python script invocation methods in a .NET environment.

## ./Tests/Python_API NET Standard
This project tests the Python script invocation methods in a .NET Standard environment.
