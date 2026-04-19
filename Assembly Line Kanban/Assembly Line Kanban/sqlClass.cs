/*
* FILE 		: sqlClass.cs
* PROJECT 	: Advanced SQL Project
* PROGRAMMER 	: Connar Thompson
* FIRST VERSION : 2026-04-19
*/
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Data.SqlClient;
using System.Configuration;

namespace Assembly_Line_Kanban
{
    /*
    * NAME		: sqlClass
    * Purpose 	: To store the methods that interact with the sql database.
    */
    internal class sqlClass
    {
        /*
        * METHOD	: getData
        * DESCRIPTION	:
        * Gets WorkstationID, complete and failed orders for each workstation and loads them into 
        * the storage datatable.
        * PARAMETERS	:
        * None
        * RETURNS	:
        * None
        */
        internal void getData()
        {
            string SQLServerName = ConfigurationManager.AppSettings["SQLConnection"];
            string connectionString = "Data Source=" + SQLServerName + ";Initial Catalog=FogLampAssemblyCT;" +
                "Integrated Security=True;Persist Security Info=False;Pooling=False;" +
                "MultipleActiveResultSets=False;Encrypt=True;TrustServerCertificate=True;Command Timeout=0";
            string command = "SELECT WorkstationID, OrdersComplete, OrdersFailed FROM Workstation;";
            
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();
                    SqlDataAdapter adapter = new SqlDataAdapter(command, connection);


                    Storage.assemblyLine = new System.Data.DataTable();
                    adapter.Fill(Storage.assemblyLine);
                }
            }
            catch
            {

            }
        }//END OF getDATA

        /*
        * METHOD	: getComplete
        * DESCRIPTION	:
        * Gets the sum of all completed orders from the sql database
        * PARAMETERS	:
        * None
        * RETURNS	:
        * None
        */
        internal void getComplete()
        {
            string SQLServerName = ConfigurationManager.AppSettings["SQLConnection"];
            string connectionString = "Data Source=" + SQLServerName + ";Initial Catalog=FogLampAssemblyCT;" +
                "Integrated Security=True;Persist Security Info=False;Pooling=False;" +
                "MultipleActiveResultSets=False;Encrypt=True;TrustServerCertificate=True;Command Timeout=0";
            string command = "SELECT SUM(OrdersComplete) FROM Workstation;";
            SqlCommand allComplete;

            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();
                    allComplete = new SqlCommand(command, connection);

                    SqlDataReader reader = allComplete.ExecuteReader();

                    reader.Read();
                    Storage.ordersComplete = reader.GetInt32(0);

                    reader.Close();
                }
            }
            catch
            {

            }
        }// END OF GET COMPLETE

        /*
        * METHOD	: getFailed
        * DESCRIPTION	:
        * Gets the sum of all failed orders from the sql database
        * PARAMETERS	:
        * None
        * RETURNS	:
        * None
        */
        internal void getFailed()
        {
            string SQLServerName = ConfigurationManager.AppSettings["SQLConnection"];
            string connectionString = "Data Source=" + SQLServerName + ";Initial Catalog=FogLampAssemblyCT;" +
                "Integrated Security=True;Persist Security Info=False;Pooling=False;" +
                "MultipleActiveResultSets=False;Encrypt=True;TrustServerCertificate=True;Command Timeout=0";
            string command = "SELECT SUM(OrdersFailed) FROM Workstation;";
            SqlCommand allFailed;

            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();
                    allFailed = new SqlCommand(command, connection);

                    SqlDataReader reader = allFailed.ExecuteReader();

                    reader.Read();
                    Storage.ordersComplete = reader.GetInt32(0);

                    reader.Close();
                }
            }
            catch
            {

            }
        }//END OF GET FAILED
    }
}