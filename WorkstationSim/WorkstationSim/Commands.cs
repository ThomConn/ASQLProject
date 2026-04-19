/*
* FILE 		: Commands.cs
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
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace WorkstationSim
{
    /*
    * NAME		: Commands
    * Purpose 	: Stores the commands to send to other programs
    */
    internal class Commands
    {
        /*
        * METHOD	: callRefill
        * DESCRIPTION	:
        * Sends the refill command for a specific Bin to the server to get it refilled.
        * PARAMETERS	:
        * int binID : The binID to send.
        * RETURNS	:
        * None
        */
        internal static async Task callRefill(int binID)
        {
            Validation valid = new Validation();
            string serverIP = valid.readAppSettings("ServerIp");
            string serverPort = valid.readAppSettings("ServerPort");
            string workerIP = valid.readAppSettings("WorkstationIp");
            TcpClient client = new TcpClient();
            await client.ConnectAsync(serverIP, int.Parse(serverPort));

            string connectionMessage = workerIP + ":" + Storage.workstationPort + ":" +
                "WORKSTATION:REFILL|" + binID.ToString() + "|";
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
