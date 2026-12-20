namespace Orias_Python_API
{
    public partial class Python_API
    {
        public Python_API()
        /*
        ===========================================================================================
        PURPOSE:
        This constructor initializes the Python_API class to a default state.
        -------------------------------------------------------------------------------------------
        INPUT:
        -------------------------------------------------------------------------------------------
        OUTPUT:
        - Initializes the Python_API class fields to their default values.
        ===========================================================================================
        */
        {
            //=============
            // Body
            //=============
            // Reset Process Class Fields
            _Python_Home = string.Empty;
            _Python_Lib = string.Empty;
            _Python_Exe = string.Empty;
            _Error_Message = string.Empty;
            _Process_State = Process_States.Uninitialized;
        } // public Python_API()
    } // public partial class Python_API
} // namespace Orias_Python_API
