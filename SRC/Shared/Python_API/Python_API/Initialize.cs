using System;
using System.IO;
using System.Collections.Generic;
using System.Text;

namespace Orias_Python_API
{
    public partial class Python_API
    {
        //=============
        // Python Environment Class Fields
        //=============
        private string _Python_Home = string.Empty;
        private string _Python_Lib = string.Empty;
        private string _Python_Exe = string.Empty;

        // Error Message
        private string _Error_Message = string.Empty;
        public string Error_Message
        {
            get { return _Error_Message; }
            //set { _Error_Message = value; }
        }

        // Python State
        private enum Process_States
        {
            Initialized,    // Python runtime configuration is valid, or the last operation completed successfully
            Process_Error,  // The library encountered an error initializing, starting, or managing the process
            Python_Error,   // Python executed but reported an execution failure
            Uninitialized   // Python_API has not successfully initialized
        }

        private Process_States _Process_State;

        public string Process_State
        {
            get
            {
                return _Process_State.ToString();
            }
        }

        public bool Initialize(bool Reset)
        {
            if (Reset == true)
            {
                // Reset Process Class Fields
                _Python_Home = string.Empty;
                _Python_Lib = string.Empty;
                _Python_Exe = string.Empty;
                _Error_Message = string.Empty;
                _Process_State = Process_States.Uninitialized;
            }

            return Initialize();
        }

        public bool Initialize()
        /*
        ===========================================================================================
        PURPOSE:
        Initializes the Python environment by setting the necessary environment variables and
        verifying the presence of python.exe.
        -------------------------------------------------------------------------------------------
        OUTPUT:
        - Returns true if the Python environment was successfully initialized; otherwise,
          returns false.
        ===========================================================================================
        */
        {
            //=============
            // Variables - Standard
            //=============
            bool Results = true;  // Assume success unless an error occurs
            string Base_Dir = AppDomain.CurrentDomain.BaseDirectory;

            //=============
            // Setup Environment
            //=============
            // Verify that the Python_API has not already been initialized
            if (_Process_State != Process_States.Uninitialized)
            {
                Results = false;
            }

            // Continue with initialization only if the previous checks passed
            if (Results == true)
            {
                // Set the Python environment variables
                _Python_Home = Path.Combine(Base_Dir, "Python");
                _Python_Lib = Path.Combine(_Python_Home, "Lib");
                Environment.SetEnvironmentVariable("PYTHONHOME", _Python_Home);
                Environment.SetEnvironmentVariable("PYTHONPATH", _Python_Lib);
                _Python_Exe = Path.Combine(_Python_Home, "python.exe");

                //=============
                // Body
                //=============
                // Identify if the Python_Exe exists at the specified location
                if (File.Exists(_Python_Exe))
                {
                    _Process_State = Process_States.Initialized;
                    Results = true;
                }
                else
                {
                    _Process_State = Process_States.Python_Error;
                    _Error_Message = $"python.exe not found at: {_Python_Exe}";
                    Results = false;
                }
            }

            //=============
            // Cleanup Environment
            //=============
            return Results;
        } // public bool Initialize()
    } // internal class Python_API
} // namespace Orias_Python_API
