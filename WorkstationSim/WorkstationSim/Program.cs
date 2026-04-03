using System.ComponentModel.DataAnnotations;
using System.Net;
using System.Net.NetworkInformation;
using WorkstationSim;

internal class Program
{
    private static void Main(string[] args)
    {
        Validation valid = new Validation();

        string serverIP = valid.readAppSettings("ServerIp");
        string serverPort = valid.readAppSettings("ServerPort");
        string workIP = valid.readAppSettings("WorkstationIp");
        string workPort = valid.randomPort();


        /*
         * Connect to Server
         * Get all workstations
         * List all workstation Nums
         * 
         * 
         */



    }




}