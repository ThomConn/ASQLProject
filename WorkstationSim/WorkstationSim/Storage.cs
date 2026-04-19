/*
* FILE 		: 
* PROJECT 	: Advanced SQL Project
* PROGRAMMER 	: Connar Thompson
* FIRST VERSION : 2026-04-19
*/
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WorkstationSim
{
    /*
    * NAME		: Storage
    * Purpose 	: To store information regarding the workstation
    */
    public static class Storage
    {
        public static int workstationPort;

        //Workstation info
        public static int workstationID;
        public static int employeeID;
        public static int harnessBinID;
        public static int reflectorBinID;
        public static int housingBinID;
        public static int lensBinID;
        public static int bulbBinID;
        public static int bezelBinID;

        //Employee Info
        public static string employeeType;
        public static int avgBuildTime;
        public static int skillVariance;
        public static int defectRate;
        public static int actualBuildTime;

        //Used when building to ensure enough are being built.
        public static int timeCoin = 0;

        //Time to Work
        public static int hours;
        public static int minutes;
        public static int timeLeft;

        //To inform when there is an empty bin so it can't build anymore.
        public static bool emptyBin = false; //True = empty/Stop, false = stuff there/keep going.

        //Refill triggers to send the message.
        public static bool harnessRefill = false;
        public static int harnessLastValue;
        public static int harnessTempStorage = 100;

        public static bool reflectorRefill = false;
        public static int reflectorLastValue;
        public static int reflectorTempStorage = 100;

        public static bool housingRefill = false;
        public static int housingLastValue;
        public static int housingTempStorage = 100;

        public static bool lensRefill = false;
        public static int lensLastValue;
        public static int lensTempStorage = 100;

        public static bool bulbRefill = false;
        public static int bulbLastValue;
        public static int bulbTempStorage = 100;

        public static bool bezelRefill = false;
        public static int bezelLastValue;
        public static int bezelTempStorage = 100;

        public static string[] refillIds;

    }
}
