using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Configuration;
using System.Net;

namespace Server
{
    internal class Validation
    {
        UserInterface UI = new UserInterface();
        internal string readAppSettings(string keyToValue)
        {
            string value;

            switch (keyToValue)
            {
                case "IpAddr":
                    //Check if IP address is okay.
                    value = ConfigurationManager.AppSettings[keyToValue];
                    break;
                case "Port":
                    //Check if port is okay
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
        }

        internal bool validCommand(string testCommand)
        {
            bool result = true;

            string[] commands = testCommand.Split(':');

            if (commands.Length != 4)
            {
                UI.ErrorMessage("Invalid command string.");
                result = false;
            }

            if (result != false)
            {
                //Validate
                //1 IP
                //2 Port
            }

            return result;
        }



    }
}
/*
 * Things to Add:
 * Add regex for ip addr
 * Add int check for port
 * Add Logger
 */