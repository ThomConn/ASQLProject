using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WorkstationSim
{
    internal class UserInterface
    {
        /*
        * METHOD	: ErrorMessage
        * DESCRIPTION	:
        * Writes a error message to the screen.
        * PARAMETERS	:
        * string message : The specific error.
        * RETURNS	:
        * None
        */
        internal void ErrorMessage(string message)
        {
            Console.WriteLine("ERROR : " + message + "\n");
        }

    }
}
