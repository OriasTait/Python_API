# Summary
This document provides instructions on how to obtain the Python interpreter that can be used in
this solution.

This walkthrough will guide you through the process of obtaining the Python interpreter version
3.15.2, making it available to the solution, and updating the solution to use the obtained
Python interpreter.

## NOTES
1. At this time, this solution is developed and tested for Windows 11. The instructions provided in
   this document are specific to this operating system. If you are using a different operating
   system, please refer to the official Python documentation for instructions on how to obtain
   the Python interpreter for your specific platform.

# Obtain the Python Interpreter
Official releases of Python can be obtained from the following official sources:
- The official Python website: https://www.python.org/downloads/
- The official FTP server: https://www.python.org/ftp/python/

Because the purpose of this solution is to use the Python interpreter as an embedded component, it
is recommended to obtain the embeddable zip file for the desired version of Python. The embeddable
zip file can be found on the official Python website under the "Windows" section of the downloads
page.

## Connect to the FTP server
We are not looking to install Python on the system, but rather to obtain the embeddable zip file
for the desired version.  This can be done by connecting to the official Python FTP server using
a web browser. The FTP server can be accessed at the URL provided above.

Once connected to the FTP server, navigate to the directory corresponding to the desired version.
For this walkthrough, we will navigate to the directory for version 3.15.2.

## Which file to download?
In side the directory for version 3.15.2, you will find several files. Look for the file named
`python-3.15.2-amd64.zip`.  This is the embeddable zip file for the 64-bit version of Python
3.15.2. Download this file to your local machine.

### NOTES
1. The `amd64` in the file name indicates that this is the 64-bit x86 version of Python.  This
   is compatible with both 64-bit and 32-bit versions of Intel processors.
1. This file is a zip file that contains the Python interpreter and the standard library. It does not
   include an installer or any additional components.  This is the recommended version to use for
   embedding Python in a C# application.
1. This file also includes the official documentation for the Python interpreter.  The first page of
   the documentation is the file `Doc/html/index.html`, accessible where the zip file is extracted.

# Make the Python interpreter available to the solution
Instead of installing the Python interpreter on the system and adding it to each of the projects
requiring it in the solution, we will make the Python interpreter available in the solution in
the repository directory `./Builds/Python/<Version Number>` or in this case:
`./Builds/Python/3.15.2`

## Steps to make the Python interpreter available to the solution
1. Create the directory `./Builds/Python/3.15.2` in the solution repository.
1. OPTIONAL: Create the directory `./Builds/Python/3.15.2 Download`.  This stores both the URL and
   downloaded file for future reference.
1. Move the downloaded file `python-3.15.2-amd64.zip` to the directory `./Builds/Python/3.15.2 Download`.
1. Save the URL where the file was downloaded from in the directory `./Builds/Python/3.15.2 Download`.
1. Extract the contents of the zip file `python-3.15.2-amd64.zip` to the directory `./Builds/Python/3.15.2`.

At this point, the Python interpreter is available in the solution repository and can be used by
the projects.

### NOTES
1. By including the version number, it allows for multiple versions of the Python interpreter to be
   available in the solution, and allows for the solution to be updated to use a different version
   of the Python interpreter in the future.

# Update the solution to use the obtained Python interpreter
The Python_API library assumes that the Python runtime is located in the root of the application.
To ensure that the desired Python interpreter is available to the application, we need to update
the project files to copy the Python interpreter from the solution repository to the output
directory during the build process.

## Steps to update the project files
These steps need to be performed for each of the projects that require the Python interpreter.
1. Open the appropriate project file.
1. Add the following XML snippet to the project file, replacing `<Version Number>` with the
   version number of the Python interpreter being used (in this case, `3.15.2`):
```xml
	<ItemGroup>
		<!-- Copy Python executable from ./Builds directory to output directory -->
		<None Include="..\..\Builds\Python\<Version Number>\**\*">
			<Link>Python\%(RecursiveDir)%(Filename)%(Extension)</Link>
			<CopyToOutputDirectory>PreserveNewest</CopyToOutputDirectory>
			<TargetPath>Python\%(RecursiveDir)%(Filename)%(Extension)</TargetPath>
		</None>
	</ItemGroup>
```

### NOTES
1. The XML snippet above copies the Python interpreter from the solution repository to the output
   directory during the build process.  This ensures that the desired Python interpreter is
   available to the application at runtime.
1. The <Link> element specifies the location of the file in the project hierarchy.  This allows
   the file to be referenced in the project without being physically located in the project
   directory.  It also displays the contents of the directory in the Solution Explorer under the
   directory `Python`.
1. The <CopyToOutputDirectory> element specifies that the file should be copied to the output
   directory during the build process.  The value `PreserveNewest` indicates that the file should
   only be copied if it is newer than the existing file in the output directory.
1. The <TargetPath> element specifies the location of the file in the output directory.  This allows
   the file to be referenced in the application without being physically located in the output
   directory.  It also displays the contents of the directory in the Solution Explorer under the
   directory `Python`.  Because the Python_API library assumes that the Python runtime is located
   in the root of the application, this ensures that the Python interpreter is available in the
   correct location for the application to use.

# References
1. Official Python website: https://www.python.org/downloads/
1. Official Python FTP server: https://www.python.org/ftp/python/
1. Python Documentation: https://docs.python.org/3/
1. Stack Overflow: https://stackoverflow.com/questions/75413249/what-does-amd64-mean-in-python-whl-files

