using Orias_Python_API;

namespace Python_API_NET
{
    class Program
    {
        private static void Run_Python_Code(ref Python_API My_Python)
        /*
        =======================================================================================
        PURPOSE:
        This method demonstrates how to execute Python code using the Orias_Python_API library.
        ---------------------------------------------------------------------------------------
        PARAMETERS:
        - My_Python: A reference to an instance of the Python_API class.
        ---------------------------------------------------------------------------------------
        NOTES:
        - This method runs several examples of Python code execution, including:
          1. Running pure Python code.
          2. Running a Python script that has errors.
          3. Running a Python script that exits with a non-zero exit code.
        =======================================================================================
        */
        {
            //=============
            // Variables - Standard
            //=============
            string My_Python_Code;

            //=============
            // Execute Python Code
            //=============
            // Example: Run pure Python code
            My_Python_Code = @"
import sys
print(sys.version)
print('Hello from Python Code!')
";
            // Run the python code only if the Python environment is initialized
            if (My_Python.Process_State == "Initialized")
            {
                // Run the python code
                My_Python.Run_Code(My_Python_Code);

                if (My_Python.Python_Exit_Code == 0)
                {
                    Console.WriteLine($"Python code output:\n{My_Python.Python_Script_Output}");
                }
                else
                {
                    Console.WriteLine($"Process State: {My_Python.Process_State.ToString()}");
                    Console.WriteLine($"Error running code:\n{My_Python.Error_Message}");
                }
                Console.WriteLine($"Python exit code: {My_Python.Python_Exit_Code}"); // Display the exit code of the last executed Python script
                Console.WriteLine(); // Add a blank line for better readability
            }

            // Example: Run a Python script that has errors
            My_Python_Code = @"
print('This will cause an error'
";
            // Run the python code only if the Python environment is initialized
            if (My_Python.Process_State == "Initialized")
            {
                // Run the python code
                My_Python.Run_Code(My_Python_Code);

                // Validate the Python code was executed successfully
                if (My_Python.Python_Exit_Code == 0)
                {
                    Console.WriteLine($"Python script output:\n{My_Python.Python_Script_Output}");
                }
                else
                {
                    Console.WriteLine($"Process State: {My_Python.Process_State.ToString()}");
                    Console.WriteLine($"Error running code:\n{My_Python.Error_Message}");
                }
                Console.WriteLine($"Python exit code: {My_Python.Python_Exit_Code}"); // Display the exit code of the last executed Python script
                Console.WriteLine(); // Add a blank line for better readability
            }
            else
            {
                // Indicate that the Python environment is not initialized and cannot run the code
                Console.WriteLine($"Python environment is not initialized. Cannot run code.");
                Console.WriteLine($"Process State: {My_Python.Process_State.ToString()}");
                Console.WriteLine($"Error running code:\n{My_Python.Error_Message}");
            }

            // Example: Run a Python script that exits with a non-zero exit code
            My_Python_Code = @"
import sys
sys.exit(5)
";
            My_Python.Initialize(true); // Re-initialize to ensure a clean state before running the next code snippet

            // Run the python code only if the Python environment is initialized
            if (My_Python.Process_State == "Initialized")
            {
                // Run the python code
                My_Python.Run_Code(My_Python_Code);

                // Validate the Python code was executed successfully
                if (My_Python.Python_Exit_Code == 0)
                {
                    Console.WriteLine($"Python script output:\n{My_Python.Python_Script_Output}");
                }
                else
                {
                    Console.WriteLine($"Process State: {My_Python.Process_State.ToString()}");
                    Console.WriteLine($"Error running code:\n{My_Python.Error_Message}");
                }
                Console.WriteLine($"Python exit code: {My_Python.Python_Exit_Code}"); // Display the exit code of the last executed Python script
                Console.WriteLine(); // Add a blank line for better readability
            }
            else
            {
                // Indicate that the Python environment is not initialized and cannot run the code
                Console.WriteLine($"Python environment is not initialized. Cannot run code.");
                Console.WriteLine($"Process State: {My_Python.Process_State.ToString()}");
                Console.WriteLine($"Error running code:\n{My_Python.Error_Message}");
            }
        } // private static void Run_Python_Code(Python_API My_Python)

        static void Main(/*string[] args*/)
        /*
        =======================================================================================
        PURPOSE:
        This program is a test of the Orias_Python_API library.
        ---------------------------------------------------------------------------------------
        NOTES:
        - This program is a .NET test of the Orias_Python_API library.
        =======================================================================================
        */
        {
            //=============
            // Variables - Standard
            //=============
            Python_API My_Python = new();

            //=============
            // Setup Environment
            //=============
            Console.WriteLine(".NET testing\n");

            //=============
            // Body
            //=============
            My_Python.Initialize();

            // Validate the Python environment initialization
            if (My_Python.Process_State == "Initialized")
            {
                Run_Python_Code(ref My_Python);
                //Run_Python_Script(ref My_Python);
            }
            else
            {
                Console.WriteLine($"Python State: {My_Python.Process_State}");
                Console.WriteLine($"Python Error Message: {My_Python.Error_Message}");
            }

            //=============
            // Cleanup Environment
            //=============
            Console.ReadLine();
        } // static void Main(string[] args)
        private static void Run_Python_Script(ref Python_API My_Python)
        {
            //=============
            // Execute Python script
            //=============
            // Example: Run a Python script that does not exist
            My_Python.Run_Script("Scripts\\Python\\Missing_Script.py");
            if (My_Python.Python_Exit_Code == 0)
            {
                Console.WriteLine($"Python script output:\n{My_Python.Python_Script_Output}");
            }
            else
            {
                Console.WriteLine($"Error running script:\n{My_Python.Error_Message}");
            }
            Console.WriteLine($"Python exit code: {My_Python.Python_Exit_Code}"); // Display the exit code of the last executed Python script
            Console.WriteLine(); // Add a blank line for better readability

            // Example: Run a Python script
            My_Python.Run_Script("Scripts\\Python\\hello.py");
            if (My_Python.Python_Exit_Code == 0)
            {
                Console.WriteLine($"Python script output:\n{My_Python.Python_Script_Output}");
            }
            else
            {
                Console.WriteLine($"Error running script:\n{My_Python.Error_Message}");
            }
            Console.WriteLine($"Python exit code: {My_Python.Python_Exit_Code}"); // Display the exit code of the last executed Python script
            Console.WriteLine(); // Add a blank line for better readability

            // Example: Run a Python script with Syntax Errors
            My_Python.Run_Script("Scripts\\Python\\Python Syntax Error.py");
            if (My_Python.Python_Exit_Code == 0)
            {
                Console.WriteLine($"Python script output:\n{My_Python.Python_Script_Output}");
            }
            else
            {
                Console.WriteLine($"Error running script:\n{My_Python.Error_Message}");
            }
            Console.WriteLine($"Python exit code: {My_Python.Python_Exit_Code}"); // Display the exit code of the last executed Python script
            Console.WriteLine(); // Add a blank line for better readability

            // Example: Run a Python script that exits with a non-zero exit code
            My_Python.Run_Script("Scripts\\Python\\Exit Non Zero Code.py");
            if (My_Python.Python_Exit_Code == 0)
            {
                Console.WriteLine($"Python script output:\n{My_Python.Python_Script_Output}");
            }
            else
            {
                Console.WriteLine($"Error running script:\n{My_Python.Error_Message}");
            }
            Console.WriteLine($"Python exit code: {My_Python.Python_Exit_Code}"); // Display the exit code of the last executed Python script
            Console.WriteLine(); // Add a blank line for better readability

            // Example: Run a Python script with arguments
            My_Python.Run_Script("Scripts\\Python\\hello.py", ["arg1", "arg with spaces"]);
            if (My_Python.Python_Exit_Code == 0)
            {
                Console.WriteLine($"Python script output:\n{My_Python.Python_Script_Output}");
            }
            else
            {
                Console.WriteLine($"Error running script:\n{My_Python.Error_Message}");
            }
            Console.WriteLine($"Python exit code: {My_Python.Python_Exit_Code}"); // Display the exit code of the last executed Python script
            Console.WriteLine(); // Add a blank line for better readability
        } // private static void Run_Python_Script(Python_API My_Python)
    } // class Program
} // namespace Python_API_NET
