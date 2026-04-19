/*
* FILE 		: Program.cs
* PROJECT 	: Advanced SQL Project
* PROGRAMMER 	: Connar Thompson
* FIRST VERSION : 2026-04-19
*/
using System.ComponentModel.DataAnnotations;
using System.Net;
using System.Net.NetworkInformation;
using System.Net.Sockets;
using System.Timers;
using WorkstationSim;

/*
* NAME		: Program
* Purpose 	: The main logic of the program.
*/
internal class Program
{
    private static System.Timers.Timer checkTimer;
    private static async Task Main(string[] args)
    {
        Validation valid = new Validation();
        SqlClass sqlClass = new SqlClass();

        string serverIP = valid.readAppSettings("ServerIp");
        string serverPort = valid.readAppSettings("ServerPort");
        string workIP = valid.readAppSettings("WorkstationIp");
        string workPort = valid.randomPort();
        Storage.workstationPort = int.Parse(workPort);
        bool allowedProgress = false;
        string workstationID = "";
        int workID;

        while (!allowedProgress)
        {
            Console.WriteLine("What workstation is this?");
            workstationID = Console.ReadLine();

            if (int.TryParse(workstationID, out workID))
            {
                //Call server and see if it is allowed.
                allowedProgress = true;
                Storage.workstationID = workID;
            }
        }
        sqlClass.getStorageInfo();

        TcpListener listener = new TcpListener(IPAddress.Parse(workIP), int.Parse(workPort));
        listener.Start();

        SetTimer();

        while (true)
        {
            TcpClient client = await listener.AcceptTcpClientAsync();
            //What to do
        }



    }//END OF MAIN

    /*
    * METHOD	: SetTimer
    * DESCRIPTION	:
    * Sets up a timer to check if a lamp has been built.
    * PARAMETERS	:
    * None
    * RETURNS	:
    * None
    * Timer Info gotten from:
    * https://learn.microsoft.com/en-us/dotnet/api/system.timers.timer?view=net-10.0
    */
    private static void SetTimer()
    {
        // Create a timer with a one second interval.
        checkTimer = new System.Timers.Timer(1000);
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
        SqlClass sqlClass = new SqlClass();
        sqlClass.checkBuild();
    }
}