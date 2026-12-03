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
    } // internal class Python_API
} // namespace Orias_Python_API
