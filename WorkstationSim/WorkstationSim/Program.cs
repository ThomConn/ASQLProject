using System.ComponentModel.DataAnnotations;
using System.Net;
using System.Net.NetworkInformation;
using System.Net.Sockets;
using System.Timers;
using WorkstationSim;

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

    private static void SetTimer()
    {
        // Create a timer with a one second interval.
        checkTimer = new System.Timers.Timer(1000);
        // Hook up the Elapsed event for the timer. 
        checkTimer.Elapsed += OnTimedEvent;
        checkTimer.AutoReset = true;
        checkTimer.Enabled = true;
    }

    private static void OnTimedEvent(object? source, ElapsedEventArgs e)
    {
        SqlClass sqlClass = new SqlClass();
        sqlClass.checkBuild();
    }

}



/*THINGS TO DO
 * 
 * -Set up SQL server connection
 * -Store info for workstation
 * -set up 1 second timer
 *  -set up total time in minutes (run time hours * 60 + run time minutes)
 *  -Every second run the finish lamp set up
 *   -time taken +60 every sec
 *   -establish build time (skill variance /100) + (1 if bad/ normal random)
 *   -while timetaken- buildtime > 0
 *    -remove build time from timetaken
 *    -run the order completed check (success/Fail)
 *    -Update the orders completed
 *    -Remove 1 from all the parts as refill
 *     -Check to see if a part is <=5
 *      -Send refill command
 * 
 */