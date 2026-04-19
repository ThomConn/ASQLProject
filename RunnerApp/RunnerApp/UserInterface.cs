using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RunnerApp
{
    internal class UserInterface
    {

        public static void topLine()
        {
            Console.WriteLine("RUNNER INFO\n");
            Console.WriteLine("------------------------\n");
            Console.WriteLine("|Station # | Part Type |\n");
            Console.WriteLine("------------------------\n");
        }//END OF TOP LINE


        public static void needRefill(string binID)
        {
            Sql sqlClass = new Sql();
            string PartID = sqlClass.getPartID(binID);
            string partName = sqlClass.getPartName(PartID);
            string stationID = sqlClass.getWorkstation(partName,PartID);

            int stationNumI = stationID.Length;
            int partNameI = partName.Length;
            const int maxSpace = 10;
            //Console.WriteLine("|Station # | Part Type |\n");

            string lineToWrite = "|" + stationID;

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

        public static void resetScreen()
        {
            Console.Clear();
            topLine();
        }

    }
}
