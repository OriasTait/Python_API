using System;
using System.IO;
using System.Collections.Generic;
using System.Text;

namespace Orias_Python_API
{
    public partial class Python_API
    {
        //=============
        // Fields
        //=============
        // Centralized Python configuration (initialized in Initialize_Python)
        private string Python_Home = string.Empty;
        private string Python_Lib = string.Empty;
        private string Python_Exe = string.Empty;

        private enum Python_States
        {
            Uninitialized,
            Initialized,
            Error
        }

        // Processing Information
        private string _Error_Message = string.Empty;
        public string Error_Message
        {
            get { return _Error_Message; }
            set { _Error_Message = value; }
        }


        // The state of the Python environment
        private Python_States _Python_State;

        public string Python_State
        {
            get
            {
                return _Python_State.ToString();
            }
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
            bool Results = true;
            string Base_Dir = AppDomain.CurrentDomain.BaseDirectory;

            //=============
            // Setup Environment
            //=============
            // Set the Python environment variables
            Python_Home = Path.Combine(Base_Dir, "Python");
            Python_Lib = Path.Combine(Python_Home, "Lib");
            Environment.SetEnvironmentVariable("PYTHONHOME", Python_Home);
            Environment.SetEnvironmentVariable("PYTHONPATH", Python_Lib);
            Python_Exe = Path.Combine(Python_Home, "python.exe");

            //=============
            // Body
            //=============
            // Identify if the Python_Exe exists at the specified location
            if (File.Exists(Python_Exe))
            {
                _Python_State = Python_States.Initialized;
                Error_Message = string.Empty;
                Results = true;
            }
            else
            {
                _Python_State = Python_States.Error;
                Error_Message = $"python.exe not found at: {Python_Exe}";
                Results = false;
            }


            //=============
            // Cleanup Environment
            //=============
            return Results;
        } // public bool Initialize()
    } // internal class Python_API
} // namespace Orias_Python_API
