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
        //private string _Error_Message = string.Empty;
        //public string Error_Message
        //{
        //    get { return _Error_Message; }
        //    //set { _Error_Message = value; }
        //}

        // Python State
        private enum Python_States
        {
            Uninitialized,
            Initialized,
            Error
        }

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
            bool Results;
            string Base_Dir = AppDomain.CurrentDomain.BaseDirectory;

            //=============
            // Setup Environment
            //=============
            // Reset Process Class Fields
            _Python_Home = string.Empty; // Reset Python_Home before initialization
            _Python_Lib = string.Empty;  // Reset Python_Lib before initialization
            _Python_Exe = string.Empty;  // Reset Python_Exe before initialization
            _Python_Process_Error = string.Empty; // Reset Python_Process_Error before initialization
            _Python_State = Python_States.Uninitialized; // Reset Python_State before initialization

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
                _Python_State = Python_States.Initialized;
                Results = true;
            }
            else
            {
                _Python_State = Python_States.Error;
                _Python_Process_Error = $"python.exe not found at: {_Python_Exe}";
                Results = false;
            }

            //=============
            // Cleanup Environment
            //=============
            return Results;
        } // public bool Initialize()
    } // internal class Python_API
} // namespace Orias_Python_API
