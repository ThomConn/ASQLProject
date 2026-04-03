/*
* FILE 		: Program.cs
* PROJECT 	: AdvancedSQL Project
* PROGRAMMER 	: Connar Thompson
* FIRST VERSION : 2026-04-02
*/
using Server;
using System.Configuration;
using System.Data;
using System.Net;
using System.Net.Sockets;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
/*
* NAME		: Program
* Purpose 	: The main program for the server.
*/
internal class Program
{
    private static async Task Main(string[] args)
    {
        Validation valid = new Validation();
        DatabaseBuilder builder = new DatabaseBuilder();
        bool canConnect = valid.connectSQL();
        DataSet dataBase = new DataSet();

        if (canConnect)
        {
            dataBase = builder.buildDatabase();
            builder.updateTables(dataBase);
        }

        string ipAddress = valid.readAppSettings("IpAddr");
        string port = valid.readAppSettings("Port");
        string comProtocol = ipAddress + ":" + port + ":SERVER";


        if (ipAddress != "ERROR" && port != "ERROR" && canConnect)
        {
            Console.WriteLine("SERVER RUNNING ON:\nIP Address : " + ipAddress + 
                "\nPort : " + port + "\n");

            TcpListener listener = new TcpListener(IPAddress.Parse(ipAddress),int.Parse(port));
            listener.Start();
            
            while (true)
            {
                TcpClient client = await listener.AcceptTcpClientAsync();
                Task task = WhatToDo(client, comProtocol, dataBase);
            }
        }
    } //END OF MAIN

    /*
    * METHOD	: WhatToDo
    * DESCRIPTION	:
    * Handles receiving the client information and then does the requested command.
    * PARAMETERS	:
    * TcpClient client : The client connection
    * string comProtocol : The start of the communication protocol to return to the client
    * RETURNS	:
    * None
    */
    private static async Task WhatToDo(TcpClient client, string comProtocol, DataSet data)
    {
        Validation valid = new Validation();
        Commands commands = new Commands();
        bool runCommand = true;
        string response = comProtocol;
        byte[] responseByte;

        using NetworkStream stream = client.GetStream();

        byte[] buffer = new byte[1024];

        int bytesRead = await stream.ReadAsync(buffer, 0, buffer.Length);

        string message = Encoding.UTF8.GetString(buffer);

        runCommand = valid.validCommand(message);

        if (!runCommand)
        {
            response += ":ERROR";
        }
        else
        {
            response += commands.whatToDo(data, message);
        }

        responseByte = Encoding.UTF8.GetBytes(response);

        await stream.WriteAsync(responseByte, 0, responseByte.Length);
        
        client.Close();
    }


}