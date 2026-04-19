/*
* FILE 		: Storage.cs
* PROJECT 	: Advanced SQL Project
* PROGRAMMER 	: Connar Thompson
* FIRST VERSION : 2026-04-19
*/
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assembly_Line_Kanban
{
    /*
    * NAME		: Storage
    * Purpose 	: To contain public information that is needed between the assembly
    * Line display and the sql Class.
    */
    public class Storage
    {
        public static DataTable assemblyLine;

        public static int ordersTotal;
        public static int ordersComplete;
        public static int ordersFailed;
    }
}
