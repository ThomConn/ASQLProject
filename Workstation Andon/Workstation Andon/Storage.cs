/*
* FILE 		: Storage.cs
* PROJECT 	: Advanced SQL Project
* PROGRAMMER 	: Connar Thompson
* FIRST VERSION : 202Y-04-18
*/
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Workstation_Andon
{
    /*
    * NAME		: Storage
    * Purpose 	: Stores the information related to the specific workstation chosen.
    */
    public static class Storage
    {

        public static string WorkstationID;

        
        public static int HarnessID;
        public static int ReflectorID;
        public static int HousingID;
        public static int LensID;
        public static int BulbID;
        public static int BezelID;

        public static bool runPopulate = false;

    }
}
