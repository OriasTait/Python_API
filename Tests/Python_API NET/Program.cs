using Orias_Python_API;

namespace Python_API_NET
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
        - This program is a .NET test of the Orias_Python_API library.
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
            Console.WriteLine(".NET testing\n");

            //=============
            // Body
            //=============
            My_Python.Initialize();

            // Validate the Python environment initialization
            if (My_Python.Python_State == "Initialized")
            {
                //Console.WriteLine("Python environment initialized successfully.");

                // Execute Python Script or perform other operations here
                // Example: My_Python.ExecuteCode("print('Hello from Python!')");

                // Example: Run a Python script that does not exist
                My_Python.Run_Script("Scripts\\Python\\Missing_Script.py");
                Console.WriteLine(); // Add a blank line for better readability

                // Example: Run a Python script
                My_Python.Run_Script("Scripts\\Python\\hello.py");
                Console.WriteLine(); // Add a blank line for better readability

                // Example: Run a Python script with arguments
                My_Python.Run_Script("Scripts\\Python\\hello.py", ["arg1", "arg with spaces"]);
            }
            else
            {
                Console.WriteLine($"Python State: {My_Python.Python_State}");
                Console.WriteLine($"Python Error Message: {My_Python.Error_Message}");
            }

            //=============
            // Cleanup Environment
            //=============
            Console.ReadLine();
        } // static void Main(string[] args)
    } // class Program
} // namespace Python_API_NET
