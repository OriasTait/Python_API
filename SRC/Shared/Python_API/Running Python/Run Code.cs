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
        public void Run_Code(string Python_Code)
        /*
        ===========================================================================================
        PURPOSE:
        Runs the provided Python code using the initialized Python environment.
        -------------------------------------------------------------------------------------------
        PARAMETERS:
        - Python_Code: The Python code to be executed.
        -------------------------------------------------------------------------------------------
        OUTPUT:
        - The method does not return a value, but it sets the following properties:
          - Python_Exit_Code: The exit code of the Python process.
          - Python_Process_Error: Any error messages produced by the Python process.
          - Python_Script_Output: The standard output produced by the Python code.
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
            // Variables - Standard
            //=============
            bool Is_Good = true; // Assume success unless an error occurs

            //=============
            // Setup Environment
            //=============
            // Validate that the Python_API has been initialized before attempting to run code
            if (_Process_State == Process_States.Uninitialized)
            {
                _Error_Message = "Python_API is not initialized. Please call Initialize() before running code.";
                Is_Good = false;
            }
            else if (_Process_State != Process_States.Initialized)
            {
                Is_Good = false;
            }
            //if (_Process_State != Process_States.Initialized)
            //{
            //    _Error_Message = "Python_API is not initialized. Please call Initialize() before running code.";
            //    _Process_State = Process_States.Process_Error;

            //    Is_Good = false; // Set Is_Good to false to indicate an error
            //}

            // Continue with running the code only if the initialization check passed
            if (Is_Good)
            {
                // Reset Process Class Fields
                _Python_Exit_Code = -1; // Reset exit code before running the script
                _Python_Script_Output = string.Empty; // Reset output before running the script
                _Error_Message = string.Empty; // Reset error before running the script

                // Update the Python_Code to ensure it is properly formatted for command line execution
                Python_Code = Quote_For_Cmd(Python_Code); // Quote the entire Python code for command line execution

                // Define the process start information
#pragma warning disable IDE0079 // Remove unnecessary suppression
#pragma warning disable IDE0090 // 'new' expression can be simplified
                ProcessStartInfo Process_Start_Info = new ProcessStartInfo
                {
                    FileName = _Python_Exe,
                    Arguments = $"-c {Python_Code}",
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
                try
                {
                    using Process? proc = Process.Start(Process_Start_Info);

                    if (proc == null)
                    {
                        _Error_Message = "Failed to start Python process.";
                        _Process_State = Process_States.Process_Error;
                        return;
                    }

                    // Read both streams concurrently and wait for process completion
                    Task<string> outputTask = proc.StandardOutput.ReadToEndAsync();
                    Task<string> errorTask = proc.StandardError.ReadToEndAsync();
                    Task waitForExitTask = Task.Run(() => proc.WaitForExit());

                    Task.WhenAll(outputTask, errorTask, waitForExitTask).GetAwaiter().GetResult();

                    _Python_Script_Output = outputTask.GetAwaiter().GetResult();
                    _Error_Message = errorTask.GetAwaiter().GetResult();

                    // Capture the exit code of the Python process
                    _Python_Exit_Code = proc.ExitCode;

                    // Classify the execution result
                    if (_Python_Exit_Code != 0)
                    {
                        _Process_State = Process_States.Python_Error;

                        if (string.IsNullOrWhiteSpace(_Error_Message))
                        {
                            _Error_Message = $"Python execution failed with exit code {_Python_Exit_Code}.";
                        }
                    }
                    else
                    {
                        _Process_State = Process_States.Initialized;
                    }
                }

                //=============
                // Cleanup Environment
                //=============
                // Catch any exceptions that occur during the process execution and update the error message and process state accordingly
                catch (Exception ex)
                {
                    _Error_Message = ex.Message;
                    _Process_State = Process_States.Process_Error;
                }
            } // if (Is_Good)
        } // public void Run_Code(string Python_Code)
    } // internal class Python_API
} // namespace Orias_Python_API
