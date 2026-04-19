/*
* FILE 		: UserInterface.cs
* PROJECT 	: Advanced SQL Project
* PROGRAMMER 	: Connar Thompson
* FIRST VERSION : 2026-04-19
*/
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WorkstationSim
{
    /*
    * NAME		: UserInterface
    * Purpose 	: To Display messages to the user.
    */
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
