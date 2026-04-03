/*
* FILE 		: Validation.cs
* PROJECT 	: AdvancedSQL Project
* PROGRAMMER 	: Connar Thompson
* FIRST VERSION : 2026-04-02
*/
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Server
{
    /*
    * NAME		: Validation
    * Purpose 	: Handels all the validation to make sure things are correct.
    */
    internal class Validation
    {
        UserInterface UI = new UserInterface();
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
                case "IpAddr":
                    //Check if IP address is okay.
                    value = ConfigurationManager.AppSettings[keyToValue];
                    break;
                case "Port":
                    //Check if port is okay
                    value = ConfigurationManager.AppSettings[keyToValue];
                    break;
                case "conString":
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

        /*
        * METHOD	: validCommand
        * DESCRIPTION	:
        * Checks to see if the command given by the client matches specifications.
        * PARAMETERS	:
        * string testCommand : The command string from the client to test.
        * RETURNS	:
        * True if it is valid false if not.
        */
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
        } //END OF VALID COMMAND

        /*
        * METHOD	: connectSQL
        * DESCRIPTION	:
        * Tries to connect to the SQL Database.
        * PARAMETERS	:
        * None
        * RETURNS	:
        * bool : True if it can connect to the database.
        */
        internal bool connectSQL()
        {
            bool result = true;
            string conString = readAppSettings("conString");

            try
            {
                using (SqlConnection connection = new SqlConnection(conString))
                {
                    connection.Open();
                }
            }
            catch 
            {
                UI.ErrorMessage("Unable to connect to Database.");
                result = false;
            }
            return result;
        }

        /*
        * METHOD	: doesTableExist
        * DESCRIPTION	:
        * Runs a basic SELECT * command on the table that they want to know if it exists.
        * PARAMETERS	:
        * string tableName : The table to check if it exists
        * RETURNS	:
        * Bool : true if it exists and false if not.
        */
        internal bool doesTableExist(string tableName)
        {
            bool result = true;
            string command = "SELECT * FROM " + tableName + ";";
            string conString = readAppSettings("conString");
 
            try 
            {
                using (SqlConnection connection = new SqlConnection(conString))
                {
                    connection.Open();
                    SqlCommand test = new SqlCommand(command,connection);
                    test.ExecuteNonQuery();
                }
            }
            catch 
            {
                result = false;
                UI.ErrorMessage("No table by the name of " + tableName + " was found in the database.");
            }

            return result;
        }


    }
}