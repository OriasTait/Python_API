using Orias_Python_API;

namespace Python_API_NET_Standard
{
    class Program
    {
        static void Main(/*string[] args*/)
        /*
        =======================================================================================
        PURPOSE:
        This program is a test of the Orias_Python_API library.
        ---------------------------------------------------------------------------------------
        NOTES:
        - This program is a .NET Standard test of the Orias_Python_API library.
        ---------------------------------------------------------------------------------------
        OUTPUT:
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
            Console.WriteLine("NET Standard testing\n");

            //=============
            // Body
            //=============
            My_Python.Initialize();

            // Validate the Python environment initialization
            if (My_Python.Process_State == "Initialized")
            {
                //=============
                // Execute Python Code
                //=============
                // Example: Run pure Python code
                string My_Python_Code = @"
import sys
print(sys.version)
print('Hello from Python Code!')
";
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

                // Example: Run a Python script that has errors
                My_Python_Code = @"
print('This will cause an error'
";
                My_Python.Run_Code(My_Python_Code);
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

                // Example: Run a Python script that exits with a non-zero exit code
                My_Python_Code = @"
import sys
sys.exit(5)
";
                My_Python.Run_Code(My_Python_Code);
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
    } // class Program
} // namespace Python_API_NET_Standard
