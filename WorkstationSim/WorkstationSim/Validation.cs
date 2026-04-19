/*
* FILE 		: Validation.cs
* PROJECT 	: Advanced SQL Project
* PROGRAMMER 	: Connar Thompson
* FIRST VERSION : 2026-04-19
*/
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;
using System.Configuration;

namespace WorkstationSim
{
    /*
    * NAME		: Validation
    * Purpose 	: To store methods related to the validation of inputs.
    */
    internal class Validation
    {
        UserInterface UI = new UserInterface();

        /*
        * METHOD	: randomPort
        * DESCRIPTION	:
        * Generates a randomPort for the workstation Simulation
        * PARAMETERS	:
        * None
        * RETURNS	:
        * string : The Port to use.
        */
        internal string randomPort()
        {
            Random rng = new Random();
            long port = rng.NextInt64(14000,15000);
            string result = port.ToString();
            return result;
        }


        /*
        * METHOD	: readAppSettings
        * DESCRIPTION	:
        * Reads the app.config file for specific keys.
        * PARAMETERS	:
        * string keyToValue : the key that you want the value to.
        * RETURNS	:
        * string : the value that was retrived or ERROR if there was an issue.
        */
        internal string readAppSettings(string keyToValue)
        {
            string value;

            switch (keyToValue)
            {
                case "ServerIp":
                    //Check if IP address is okay.
                    value = ConfigurationManager.AppSettings[keyToValue];
                    break;
                case "ServerPort":
                    //Check if port is okay
                    value = ConfigurationManager.AppSettings[keyToValue];
                    break;
                case "WorkstationIp":
                    value = ConfigurationManager.AppSettings[keyToValue];
                    break;
                case "":
                    UI.ErrorMessage("Issue retrieving " + keyToValue + " from config file. Ensure value is not blank.");
                    value = "ERROR";
                    break;
                default:
                    UI.ErrorMessage(keyToValue + " is not recognized.");
                    value = "ERROR";
                    break;
            }

            return value;
        } //END OF READ APP SETTINGS

    }
}