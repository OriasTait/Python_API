using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Text;

namespace Orias_Python_API
{
    public partial class Python_API
    {
        private string Quote_For_Cmd(string s)
        /*
        ===========================================================================================
        PURPOSE:
        Quotes a string for command-line usage, ensuring that it is properly escaped.
        -------------------------------------------------------------------------------------------
        INPUT:
        - s: The string to be quoted for command-line usage.
        -------------------------------------------------------------------------------------------
        OUTPUT:
        - Returns the quoted string suitable for command-line usage.
        ===========================================================================================
        */
        {
            if (string.IsNullOrEmpty(s))
                return "\"\"";

            return "\"" + s.Replace("\"", "\\\"") + "\"";
        } // private string Quote_For_Cmd(string s)

        public bool Run_Script(string Script_Path, string[]? Script_Args = null)
        /*
        ===========================================================================================
        PURPOSE:
        Runs a Python script using the initialized Python environment.
        -------------------------------------------------------------------------------------------
        INPUT:
        - scriptPath: The path to the Python script to be executed.
        -------------------------------------------------------------------------------------------
        OUTPUT:
        - Returns true if the script was successfully executed; otherwise, returns false.
        -------------------------------------------------------------------------------------------
        NOTES:
        - The warning IDE0090 is suppressed because the simplified 'new' expression is not
          supported in .NET Standard.
        - The warning IDE0079 is suppressed because the suppression is necessary for the
          'new' expression simplification.
        ===========================================================================================
        */
        {
            //=============
            // Variables - Standard
            //=============
            bool Results;

            //=============
            // Setup Environment
            //=============
            Console.WriteLine($"Running Python script: {Script_Path}");

            if (Script_Args == null || Script_Args.Length == 0)
            {
                Console.WriteLine("With arguments: none");
            }
            else
            {
                Console.WriteLine("With arguments:");

                for (int i = 0; i < Script_Args.Length; i++)
                {
                    int parameterIndex = i + 1;
                    Console.WriteLine($"Parameter {parameterIndex}: {Script_Args[i]}");
                }
            }

            Console.WriteLine(); // Add a blank line for better readability

            // Build the command-line arguments: script path followed by any script args
            string quotedScriptPath = Quote_For_Cmd(Script_Path);
            string quotedArgs = Script_Args == null ? string.Empty : " " + string.Join(" ", Array.ConvertAll(Script_Args, Quote_For_Cmd));
            string arguments = quotedScriptPath + quotedArgs;

            // Define the process start information
#pragma warning disable IDE0079 // Remove unnecessary suppression
#pragma warning disable IDE0090 // 'new' expression can be simplified
            ProcessStartInfo Process_Start_Info = new ProcessStartInfo
            {
                FileName = Python_Exe,
                Arguments = arguments,
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                UseShellExecute = false,
                CreateNoWindow = true
            };
#pragma warning restore IDE0090 // 'new' expression can be simplified
#pragma warning restore IDE0079 // Remove unnecessary suppression

            //=============
            // Body
            //=============
            using Process? proc = Process.Start(Process_Start_Info);
            if (proc == null)
            {
                Console.Error.WriteLine($"Failed to start Python process for script {Script_Path}.");
                return false;
            }

            // Read both streams and wait for exit to avoid deadlocks
            string output = proc.StandardOutput.ReadToEnd();
            string error = proc.StandardError.ReadToEnd();
            proc.WaitForExit();

            Console.WriteLine($"Output from script {Script_Path}:");
            Console.WriteLine(output);

            if (!string.IsNullOrEmpty(error))
            {
                Console.WriteLine($"Error from script {Script_Path}:");
                Console.Error.WriteLine(error);
            }

            Console.WriteLine($"Python exit code: {proc.ExitCode}");

            Results = true;

            //=============
            // Cleanup Environment
            //=============
            return Results;
        } // public bool Initialize()
    } // internal class Python_API
} // namespace Orias_Python_API
