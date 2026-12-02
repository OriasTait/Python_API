using Orias_Python_API;

namespace Python_API_NET_Standard
{
    class Program
    {
        static void Main(/*string[] args*/)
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

            Console.WriteLine($"Python State: {My_Python.Python_State}");
            Console.WriteLine($"Python Error Message: {My_Python.Error_Message}");

            //=============
            // Cleanup Environment
            //=============
            Console.ReadLine();
        } // static void Main(string[] args)
    } // class Program
} // namespace Python_API_NET_Standard
