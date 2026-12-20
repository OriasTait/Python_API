using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Text;
using System.Threading.Tasks;

namespace Orias_Python_API
{
    public partial class Python_API
    {
        //=============
        // Process Class Fields
        //=============
        private int _Python_Exit_Code;
        public int Python_Exit_Code
        {
            get { return _Python_Exit_Code; }
        }

        private string? _Python_Process_Error;
        public string? Python_Process_Error
        {
            get { return _Python_Process_Error; }
        }

        private string? _Python_Script_Output;
        public string? Python_Script_Output
        {
            get { return _Python_Script_Output; }
        }

        private string Quote_For_Cmd(string The_Quoted_String)
        /*
        ===========================================================================================
        PURPOSE:
        Quotes a string for command-line usage, ensuring that it is properly escaped.
        -------------------------------------------------------------------------------------------
        INPUT:
        - The_Quoted_String: The string to be quoted for command-line usage.
        -------------------------------------------------------------------------------------------
        OUTPUT:
        - Returns the quoted string suitable for command-line usage.
        ===========================================================================================
        */
        {
            if (string.IsNullOrEmpty(The_Quoted_String))
                return "\"\"";

            return "\"" + The_Quoted_String.Replace("\"", "\\\"") + "\"";
        } // private string Quote_For_Cmd(string The_Quoted_String)

        public void Run_Script(string Script_Path, string[]? Script_Args = null)
        /*
        ===========================================================================================
        PURPOSE:
        Runs a Python script using the initialized Python environment.
        -------------------------------------------------------------------------------------------
        PARAMETERS:
        - Script_Path: The path to the Python script to be executed.
        - Script_Args: An optional array of arguments to be passed to the Python script.
        -------------------------------------------------------------------------------------------
        OUTPUT:
        - The method does not return a value, but it sets the following properties:
          - Python_Exit_Code: The exit code of the Python process.
          - Python_Process_Error: Any error messages produced by the Python process.
          - Python_Script_Output: The standard output produced by the Python script.
        -------------------------------------------------------------------------------------------
        NOTES:
        - Warnings are suppressed to keep the error list clean; allowing for easier identification
          of current issues.
        - The warnings being suppressed are:
          - IDE0090: suppressed because the simplified 'new' expression is not supported in .NET
            Standard (C# 8).
          - IDE0079: suppressed because the suppression is necessary for the 'new' expression
            simplification.
        ===========================================================================================
        */
        {
            //=============
            // Setup Environment
            //=============
            // Reset Process Class Fields
            _Python_Exit_Code = -1; // Reset exit code before running the script
            _Python_Script_Output = string.Empty; // Reset output before running the script
            _Python_Process_Error = string.Empty; // Reset error before running the script

            // Build the command-line arguments: script path followed by any script args
            string quotedScriptPath = Quote_For_Cmd(Script_Path);
            string quotedArgs = Script_Args == null ? string.Empty : " " + string.Join(" ", Array.ConvertAll(Script_Args, Quote_For_Cmd));
            string arguments = quotedScriptPath + quotedArgs;

            // Define the process start information
#pragma warning disable IDE0079 // Remove unnecessary suppression
#pragma warning disable IDE0090 // 'new' expression can be simplified
            ProcessStartInfo Process_Start_Info = new ProcessStartInfo
            {
                FileName = _Python_Exe,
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
            // Validate the process start information
            using Process? proc = Process.Start(Process_Start_Info);
            if (proc == null)
            {
                _Python_Process_Error = $"Failed to start Python process for script {Script_Path}.";
                return;
            }

            // Read both streams concurrently and wait for process completion
            Task<string> outputTask = proc.StandardOutput.ReadToEndAsync();
            Task<string> errorTask = proc.StandardError.ReadToEndAsync();
            Task waitForExitTask = Task.Run(() => proc.WaitForExit());

            Task.WhenAll(outputTask, errorTask, waitForExitTask).GetAwaiter().GetResult();

            _Python_Script_Output = outputTask.GetAwaiter().GetResult();
            _Python_Process_Error = errorTask.GetAwaiter().GetResult();

            //=============
            // Cleanup Environment
            //=============
            // Capture the exit code of the Python process
            _Python_Exit_Code = proc.ExitCode;
        } // public void Run_Script(string Script_Path, string[]? Script_Args = null)
    } // internal class Python_API
} // namespace Orias_Python_API
