/*
* FILE 		: SqlClass.cs
* PROJECT 	: Advanced SQL Project
* PROGRAMMER 	: Connar Thompson
* FIRST VERSION : 202Y-04-18
*/
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;


namespace Workstation_Andon
{
    /*
    * NAME		: SqlClass
    * Purpose 	: Stores the methods for communication with the sql server.
    */
    internal class SqlClass
    {

        /*
        * METHOD	: gotWorkstations
        * DESCRIPTION	:
        * Gets all the workstationID's to populate the combo box for selecting what
        * workstation
        * PARAMETERS	:
        * None
        * RETURNS	:
        * string [] : an array of strings that contain all the workstationID's
        */
        internal string[] gotWorkstations()
        {
            string[] result;
            string[] buffer = new string[100];
            string getId = "SELECT WorkstationID FROM Workstation;";
            string SQLServerName = ConfigurationManager.AppSettings["SQLConnection"];
            string connectionString = "Data Source=" + SQLServerName + ";Initial Catalog=FogLampAssemblyCT;" +
                "Integrated Security=True;Persist Security Info=False;Pooling=False;" +
                "MultipleActiveResultSets=False;Encrypt=True;TrustServerCertificate=True;Command Timeout=0";
            SqlCommand getIdcommand;
            int incrementer = 0;

            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();
                    getIdcommand = new SqlCommand(getId, connection);

                    SqlDataReader reader = getIdcommand.ExecuteReader();

                    while (reader.Read())
                    {
                        buffer[incrementer] = reader.GetInt32(0).ToString();
                        incrementer++;
                    }
                    reader.Close();
                }
            }
            catch
            {
                buffer = null;
            }

            if (buffer != null)
            {
                result = new string[incrementer];
                int resIncrementer = 0;

                while (resIncrementer < incrementer)
                {
                    result[resIncrementer] = buffer[resIncrementer];

                    resIncrementer++;
                }
            }
            else
            {
                result = null;
            }

            return result;
        } // END OF GOT WORKSTATIONS

        /*
        * METHOD	: maxAmount
        * DESCRIPTION	:
        * Gets the refill amount for the specific part
        * PARAMETERS	:
        * int partNum : the number of the part you are looking for.
        * RETURNS	:
        * int : the refill amount for the specified part
        */
        internal int maxAmount(int partNum)
        {
            int result = 0;
            string getRefill = "SELECT RefillAmount FROM Parts WHERE PartID = " + partNum.ToString() +";";
            string SQLServerName = ConfigurationManager.AppSettings["SQLConnection"];
            string connectionString = "Data Source=" + SQLServerName + ";Initial Catalog=FogLampAssemblyCT;" +
                "Integrated Security=True;Persist Security Info=False;Pooling=False;" +
                "MultipleActiveResultSets=False;Encrypt=True;TrustServerCertificate=True;Command Timeout=0";
            SqlCommand getMax;

            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();

                    getMax = new SqlCommand(getRefill, connection);
                    SqlDataReader reader = getMax.ExecuteReader();
                    reader.Read();
                    result = reader.GetInt32(0);
                    reader.Close();
                }
            }
            catch
            {
                result = 0;
            }
            return result;
        }//END OF MAX AMOUNT

        /*
        * METHOD	: currentAmount
        * DESCRIPTION	:
        * Gets the current quantity from a bin.
        * PARAMETERS	:
        * int binID : the bin ID you want the quantity for.
        * RETURNS	:
        * int : the current quantity of the specified bin
        */
        internal int currentAmount(int binID)
        {
            int result = 0;

            string getAmount = "SELECT Quantity FROM Bins WHERE BinID = " + binID + ";";
            string SQLServerName = ConfigurationManager.AppSettings["SQLConnection"];
            string connectionString = "Data Source=" + SQLServerName + ";Initial Catalog=FogLampAssemblyCT;" +
                "Integrated Security=True;Persist Security Info=False;Pooling=False;" +
                "MultipleActiveResultSets=False;Encrypt=True;TrustServerCertificate=True;Command Timeout=0";
            SqlCommand getQuant;

            try 
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();

                    getQuant = new SqlCommand(getAmount, connection);
                    SqlDataReader reader = getQuant.ExecuteReader();
                    reader.Read();
                    result = reader.GetInt32(0);

                    reader.Close();
                }
            }
            catch 
            {
            
            }
            return result;
        }//END OF GET CURRENT AMOUNT

        /*
        * METHOD	: getBinID
        * DESCRIPTION	:
        * Gets the bin ID's for each of the parts and stores them.
        * PARAMETERS	:
        * int workID : The workstation ID you want the bin #'s for.
        * RETURNS	:
        * None
        */
        internal void getBinID(int workID)
        {
            string workstationBin = "SELECT * FROM Workstation WHERE WorkstationID = " + workID + ";";
            string SQLServerName = ConfigurationManager.AppSettings["SQLConnection"];
            string connectionString = "Data Source=" + SQLServerName + ";Initial Catalog=FogLampAssemblyCT;" +
                "Integrated Security=True;Persist Security Info=False;Pooling=False;" +
                "MultipleActiveResultSets=False;Encrypt=True;TrustServerCertificate=True;Command Timeout=0";

            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();
                    SqlDataAdapter infoGet = new SqlDataAdapter(workstationBin, connection);
                    DataSet workstation = new DataSet();

                    infoGet.Fill(workstation, "Workstation");

                    foreach (DataRow row in workstation.Tables["Workstation"].Rows)
                    {
                        Storage.HarnessID = int.Parse(row.ItemArray[2].ToString());
                        Storage.ReflectorID = int.Parse(row.ItemArray[3].ToString());
                        Storage.HousingID = int.Parse(row.ItemArray[4].ToString());
                        Storage.LensID = int.Parse(row.ItemArray[5].ToString());
                        Storage.BulbID = int.Parse(row.ItemArray[6].ToString());
                        Storage.BezelID = int.Parse(row.ItemArray[7].ToString());
                    }

                }
            }
            catch
            {

            }
        }//END OF GET BIN ID
    }
}
