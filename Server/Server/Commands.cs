/*
* FILE 		: Commands.cs
* PROJECT 	: AdvancedSQL Project
* PROGRAMMER 	: Connar Thompson
* FIRST VERSION : 2026-04-02
*/
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Server
{
    /*
    * NAME		: Commands
    * Purpose 	: Has all the commands for interacting with all the other programs.
    */
    internal class Commands
    {
        /*
        * METHOD	: sendDataWorkstation
        * DESCRIPTION	:
        * Sends the information to the workstation
        * PARAMETERS	:
        * DataSet data : The DataSet that holds the data to send.
        * string workNum : The workstation Number
        * RETURNS	:
        * string : the message to send to the workstation
        */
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

        /*
        * METHOD	: whatToDo
        * DESCRIPTION	:
        * Parses the information being sent in and figures out what is being asked
        * and then executes on it.
        * PARAMETERS	:
        * DataSet data : The data that will be passed to whatever is being asked to do.
        * string message : The message of what is being asked.
        * RETURNS	:
        * string : a response message.
        */
        internal string whatToDo(DataSet data, string message)
        {
            int numberBuffer = 0;
            string[] parseMessage = message.Split(':');
            string response = "";
            string[] parseCommand;

            switch (parseMessage[2].ToUpper())
            {
                case ("WORKSTATION"):
                    parseCommand = parseMessage[3].Split("|");

                    switch (parseCommand[0].ToUpper())
                    {
                        case ("GETINFO"):
                            Int32.TryParse(parseCommand[1], out numberBuffer);
                            response = sendDataWorkstation(data, numberBuffer.ToString());
                            break;
                        case ("REFILL"):
                            int.TryParse(parseCommand[1], out numberBuffer);
                            sendRefillInfo(numberBuffer);
                            break;
                        default:
                            break;
                    }
                    break;//END OF WORKSTATION
                case ("RUNNER"):
                    parseCommand = parseMessage[3].Split("|");

                    switch (parseCommand[0].ToUpper())
                    {
                        case ("INFO"):
                            Storage.runnerIP = parseMessage[0];
                            Storage.runnerPort = parseMessage[1];
                            break;
                        default:
                            break;
                    }
                    break;//END OF RUNNER
                default:
                    break;//END OF DEFAULT
            }
            return response;
        }

        /*
        * METHOD	: sendRefillInfo
        * DESCRIPTION	:
        * Builds the message to send to the runner to tell it what bin to refill.
        * PARAMETERS	:
        * int BinID : The binID that needs refilling.
        * RETURNS	:
        * None
        */
        private static async Task sendRefillInfo(int BinID)
        {
            if (Storage.runnerIP != "" && Storage.runnerPort != "")
            {
                Validation valid = new Validation();
                string ipAddress = valid.readAppSettings("IpAddr");
                string port = valid.readAppSettings("Port");

                TcpClient client = new TcpClient();
                await client.ConnectAsync(Storage.runnerIP, int.Parse(Storage.runnerPort));

                string connectionMessage = ipAddress + ":" + port + ":SERVER:REFILL|"+ BinID.ToString();

                using NetworkStream stream = client.GetStream();

                byte[] message = Encoding.UTF8.GetBytes(connectionMessage);

                await stream.WriteAsync(message, 0, message.Length);

                byte[] buffer = new byte[1024];
                int bufferRead = await stream.ReadAsync(buffer, 0, buffer.Length);
                //The message that was sent back.
                string response = Encoding.UTF8.GetString(buffer);
            }
        }
    }
}