/*
* FILE 		: Commands.cs
* PROJECT 	: AdvancedSQL Project
* PROGRAMMER 	: Connar Thompson
* FIRST VERSION : 2026-04-02
*/
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Data.SqlClient;

namespace Server
{
    /*
    * NAME		: Commands
    * Purpose 	: Has all the commands for interacting with all the other programs.
    */
    internal class Commands
    {
        
        internal string sendDataWorkstation(DataSet data, string workNum)
        {
            string messageProtocol = ":";
            string[] message = new string[12];
            string employeeID = "";
            string employeeType = "";
            string[] PartID = new string[6];
            bool foundInfo = false;
            bool keepGoing = true;
            int foundParts = 0;

            message[0] = workNum;

            //Gets EmployeeID
            foreach (DataRow workRow in data.Tables["Workstation"].Rows)
            {
                if (workNum == workRow.ItemArray[0].ToString() && !foundInfo)
                {
                    employeeID = workRow.ItemArray[1].ToString();

                    PartID[0] = workRow.ItemArray[2].ToString(); 
                    PartID[1] = workRow.ItemArray[3].ToString();
                    PartID[2] = workRow.ItemArray[4].ToString();
                    PartID[3] = workRow.ItemArray[5].ToString();
                    PartID[4] = workRow.ItemArray[6].ToString();
                    PartID[5] = workRow.ItemArray[7].ToString();

                    foundInfo = true;
                }
            }

            foundInfo = false;

            foreach (DataRow configRow in data.Tables["ConfigTable"].Rows)
            {
                if (configRow.ItemArray[0].ToString() == workNum && !foundInfo)
                {
                    message[1] = configRow.ItemArray[1].ToString();
                    message[2] = configRow.ItemArray[2].ToString();
                    foundInfo = true;
                }
            }

            foundInfo = false;

            //Gets employee type
            foreach (DataRow empRow in data.Tables["Employees"].Rows)
            {
                if (employeeID == empRow.ItemArray[0].ToString() && !foundInfo)
                {
                    employeeType = empRow.ItemArray[1].ToString();
                    foundInfo = true;
                }
            }

            foundInfo = false;

            foreach (DataRow typeRow in data.Tables["EmployeeTypes"].Rows)
            {
                if (employeeType == typeRow.ItemArray[0].ToString() && !foundInfo)
                {
                    message[3] = typeRow.ItemArray[1].ToString(); 
                    message[4] = typeRow.ItemArray[2].ToString();
                    message[5] = typeRow.ItemArray[3].ToString();
                    foundInfo = true;
                }
            }

            foundInfo = false;
            int messageI = 6;
            foreach (DataRow binRow in data.Tables["Bins"].Rows)
            {
                foreach (string part in PartID)
                {
                    if (part == binRow.ItemArray[0].ToString())
                    {
                        message[messageI] = binRow.ItemArray[2].ToString();
                        messageI++;
                        foundParts++;
                    }
                }
            }

            foreach (string msg in message)
            {
                messageProtocol += msg + "|" ;
            }


            return messageProtocol;
        }//END OF SEND DATA WORKSTATION


        internal string whatToDo(DataSet data, string message)
        {
            int numberBuffer = 0;
            string[] parseMessage = message.Split(':');
            string response = "";

            //ADD VAKIDATION FOR WHOS ASKING

            if (parseMessage[2].ToUpper() == "WORKSTATION")
            {
                string[] parseCommand = parseMessage[3].Split("|");

                switch (parseCommand[0])
                {
                    case ("GETINFO"):
                        Int32.TryParse(parseCommand[1], out numberBuffer);
                        response = sendDataWorkstation(data, numberBuffer.ToString());
                        break;
                    default:
                        break;
                }


               
            }


            return response;
        }



    }
}
/*
* METHOD	:
* DESCRIPTION	:
*
* PARAMETERS	:
*
* RETURNS	:
*
*/