namespace Orias_Python_API
{
    public partial class Python_API
    {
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
            //=============
            // Body
            //=============
            if (string.IsNullOrEmpty(The_Quoted_String))
                return "\"\"";

            //=============
            // Cleanup Environment
            //=============
            return "\"" + The_Quoted_String.Replace("\"", "\\\"") + "\"";
        } // private string Quote_For_Cmd(string The_Quoted_String)
    } // public partial class Python_API
} // namespace Orias_Python_API
