/*
* FILE 		: Program.cs
* PROJECT 	: Advanced SQL Project
* PROGRAMMER 	: Connar Thompson
* FIRST VERSION : 2026-04-19
*/
using RunnerApp;
using System;
using System.Configuration;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Timers;
using static System.Runtime.InteropServices.JavaScript.JSType;
using System.Timers;

/*
* NAME		: Runner
* Purpose 	: Handles the main logic of the program for 
* refilling bins.
*/
public class Runner
{
    private static System.Timers.Timer checkTimer;
    private static async Task Main()
    {
        UserInterface.topLine();

        //Gets info from app.config
        string serverIp = ConfigurationManager.AppSettings["ServerIP"];
        string serverPort = ConfigurationManager.AppSettings["ServerPort"];
        string port = ConfigurationManager.AppSettings["UsePort"];

        string localIp = await getLanIp();
        
        string runnerInfo = localIp + ":" + port;

        //List<string> binID = new List<string>();
        Sql sql = new Sql();

        //REPLACE 15000 WITH APP SETTING SERVER PORT
        await sendServerInfo(serverIp, serverPort, runnerInfo);

        TcpListener listener = new TcpListener(IPAddress.Parse(localIp), int.Parse(port));
        listener.Start();

        SetTimer();

        while (true)
        {
            TcpClient client = await listener.AcceptTcpClientAsync();
            getBinId(client, runnerInfo);
        }

        checkTimer.Stop();
        checkTimer.Dispose();

    }//END OF MAIN

    /*
    * METHOD	: getLanIp
    * DESCRIPTION	:
    * Gets the computers IPV4 Ip address to use to send information to the 
    * server for communication.
    * PARAMETERS	:
    * None
    * RETURNS	:
    * string : The IPV4 Ip address
    */
    internal static async Task<string> getLanIp()
    {
        string hostName = Dns.GetHostName();
        IPHostEntry localhost = await Dns.GetHostEntryAsync(hostName);
        return localhost.AddressList.Last().ToString();
    }

    /*
    * METHOD	: sendServerInfo
    * DESCRIPTION	:
    * Sends the server the info needed to communicate with it.
    * PARAMETERS	:
    * string serverIp : the IPV4 address of the runner
    * string serverPort : the port that the runner will be listening on
    * string runnerInfo : The combined port and IP address to be parsed by the server.
    * RETURNS	:
    * None
    */
    internal static async Task sendServerInfo(string serverIp, string serverPort, string runnerInfo)
    {
        TcpClient client = new TcpClient();
        await client.ConnectAsync(serverIp, int.Parse(serverPort));
        string connectionMessage = runnerInfo + ":RUNNER:INFO|";

        using NetworkStream stream = client.GetStream();

        byte[] message = Encoding.UTF8.GetBytes(connectionMessage);

        await stream.WriteAsync(message, 0, message.Length);

        byte[] buffer = new byte[1024];
        int bufferRead = await stream.ReadAsync(buffer, 0, buffer.Length);
        //The message that was sent back.
        string response = Encoding.UTF8.GetString(buffer);

    }

    /*
    * METHOD	: SetTimer
    * DESCRIPTION	:
    * Sets up a timer to reload the bins every 5 seconds
    * PARAMETERS	:
    * None
    * RETURNS	:
    * None
    * Timer Info gotten from:
    * https://learn.microsoft.com/en-us/dotnet/api/system.timers.timer?view=net-10.0
    */
    private static void SetTimer()
    {
        // Create a timer with a five second interval.
        checkTimer = new System.Timers.Timer(5000);
        // Hook up the Elapsed event for the timer. 
        checkTimer.Elapsed += OnTimedEvent;
        checkTimer.AutoReset = true;
        checkTimer.Enabled = true;
    }

    /*
    * METHOD	: OnTimedEvent
    * DESCRIPTION	:
    * This is called when the timer is set off
    * PARAMETERS	:
    * None
    * RETURNS	:
    * None
    */
    private static void OnTimedEvent(object? source, ElapsedEventArgs e)
    {
        Sql sql = new Sql();
        sql.refillBoxes();
    }

    /*
    * METHOD	: getBinID
    * DESCRIPTION	:
    * Parses incoming messages to get the binID from it.
    * PARAMETERS	:
    * TcpClient client : The client that is getting a message from somewhere.
    * string runnerInfo : The start of the message to send back to the server.
    * RETURNS	:
    * None
    */
    private static async Task getBinId(TcpClient client,string runnerInfo)
    {
        string response = runnerInfo;
        byte[] responseByte;

        using NetworkStream stream = client.GetStream();

        byte[] buffer = new byte[1024];

        int bytesRead = await stream.ReadAsync(buffer, 0, buffer.Length);

        string message = Encoding.UTF8.GetString(buffer);

        string[] parseMessage = message.Split(":");

        if (parseMessage[2].ToUpper() == "SERVER")
        {
            string[] parseData = parseMessage[3].Split("|");

            if (parseData[0].ToUpper() == "REFILL")
            {
                Storage.binId.Add(parseData[1]);
                UserInterface.needRefill(parseData[1]);
            }
        }
    }
}