using Server;
using System.Configuration;
using System.Net;
using System.Net.Sockets;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
internal class Program
{
    
    private static async Task Main(string[] args)
    {
        Validation valid = new Validation();

        string ipAddress = valid.readAppSettings("IpAddr");
        string port = valid.readAppSettings("Port");
        string comProtocol = ipAddress + ":" + port;

        if (ipAddress != "ERROR" && port != "ERROR")
        {
            Console.WriteLine("SERVER RUNNING ON:\nIP Address : " + ipAddress + 
                "\nPort : " + port + "\n");

            TcpListener listener = new TcpListener(IPAddress.Parse(ipAddress),int.Parse(port));
            listener.Start();
            
            while (true)
            {
                TcpClient client = await listener.AcceptTcpClientAsync();
                Task task = WhatToDo(client, comProtocol);
            }
        }
    } //END OF MAIN

    private static async Task WhatToDo(TcpClient client, string comProtocol)
    {
        Validation valid = new Validation();
        bool runCommand = true;
        string response = comProtocol;
        byte[] responseByte;

        using NetworkStream stream = client.GetStream();

        byte[] buffer = new byte[1024];

        int bytesRead = await stream.ReadAsync(buffer, 0, buffer.Length);

        string message = Encoding.UTF8.GetString(buffer);

        runCommand = valid.validCommand(message);

        if (runCommand)
        {
            response += ":SERVER:RECEIVED";
        }
        else
        {
            response += ":SERVER:ERROR";
        }

        responseByte = Encoding.UTF8.GetBytes(response);

        await stream.WriteAsync(responseByte, 0, responseByte.Length);

        client.Close();

        if (runCommand)
        {
            //DO WHAT WAS ASKED
        }
    }


}
/*
 * Psedo woodo
 * 
 * Load data into classes from db
 * 
 * listen for clients
 * parse client info
 * 
 * respond appropriately
 * 
 */