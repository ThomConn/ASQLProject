/*
* FILE 		: UserInterface.cs
* PROJECT 	: Advanced SQL Project
* PROGRAMMER 	: Connar Thompson
* FIRST VERSION : 2026-04-19
*/
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RunnerApp
{
    /*
    * NAME		: UserInterface
    * Purpose 	: To handle the display of information to the user.
    */
    internal class UserInterface
    {
        /*
        * METHOD	: topLine
        * DESCRIPTION	:
        * Displays the top of the page of information for the user.
        * PARAMETERS	:
        * None
        * RETURNS	:
        * None
        */
        public static void topLine()
        {
            Console.WriteLine("RUNNER INFO\n");
            Console.WriteLine("------------------------\n");
            Console.WriteLine("|Station # | Part Type |\n");
            Console.WriteLine("------------------------\n");
        }//END OF TOP LINE

        /*
        * METHOD	: needRefill
        * DESCRIPTION	:
        * Calls on the sql methods to get the information needed and then fills
        * displays the appropriate information to the user.
        * PARAMETERS	:
        * string binID : The ID number for the bin that needs to be refilled.
        * RETURNS	:
        * None
        */
        public static void needRefill(string binID)
        {
            Sql sqlClass = new Sql();
            string PartID = sqlClass.getPartID(binID);
            string partName = sqlClass.getPartName(PartID);
            string stationID = sqlClass.getWorkstation(partName,PartID);

            int stationNumI = stationID.Length;
            int partNameI = partName.Length;
            const int maxSpace = 10;

            string lineToWrite = "|" + stationID;
            
            //Used to maintain spacing.
            while (stationNumI <= maxSpace)
            {
                lineToWrite += " ";
            }

            lineToWrite += "|" + partName;

            while (partNameI <= maxSpace)
            {
                lineToWrite += " ";
            }

            lineToWrite += "|\n";

            Console.WriteLine(lineToWrite);
        }//END OF NEED REFILL

        /*
        * METHOD	: resetScreen
        * DESCRIPTION	:
        * Clears the screen of previous messages and then rewrites the 
        * top of the information for the user.
        * PARAMETERS	:
        * None
        * RETURNS	:
        * None
        */
        public static void resetScreen()
        {
            Console.Clear();
            topLine();
        }
    }
}
