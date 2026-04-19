/*
* FILE 		: FillSql.cs
* PROJECT 	: AdvancedSQL Project
* PROGRAMMER 	: Connar Thompson
* FIRST VERSION : 2026-04-02
*/
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Server
{
    /*
    * NAME		: FillSql
    * Purpose 	: Gets all the information from the sql server that it needs to run.
    */
    internal class FillSql
    {
        Validation valid = new Validation();

        /*
        * METHOD	: fillAll
        * DESCRIPTION	:
        * Gets the information from the sql database and saves it to a dataset
        * PARAMETERS	:
        * None
        * RETURNS	:
        * DataSet : The dataset with all the information needed.
        */
        internal DataSet fillAll()
        {
            DatabaseBuilder builder = new DatabaseBuilder();
            DataSet data = builder.buildDatabase();

            data.Tables["Workstation"].Clear();
            data.Tables["Bins"].Clear();
            data.Tables["Employees"].Clear();
            data.Tables["Parts"].Clear();
            
            bool keepGoing = updateParts(data);

            if (keepGoing)
            {
                builder.getTable(data, "Parts");
                keepGoing = updateBins(data);
            }
            if (keepGoing)
            {
                keepGoing = updateEmployees(data);
            }
            if (keepGoing)
            {
                keepGoing = updateWorkstations(data);
            }
            return data;
        }

        /*
        * METHOD	: updateParts
        * DESCRIPTION	:
        * Updates the parts refill amount based on the config table.
        * PARAMETERS	:
        * DataSet data : The dataset that has the config table information on it.
        * RETURNS	:
        * bool : True if successfully updated and false if not.
        */
        internal bool updateParts(DataSet data)
        {
            bool result = true;
            int partIter = 1;
            string updatePart = "";
            string conString = valid.readAppSettings("conString");
            string partValue = "";
            SqlCommand update = new SqlCommand();

            using (SqlConnection connection = new SqlConnection(conString))
            {
                connection.Open();
                SqlTransaction transaction = connection.BeginTransaction();

                try 
                {
                    while (partIter <= 6)
                    {
                        partValue = data.Tables["ConfigTable"].Rows[0].ItemArray[partIter + 3].ToString();
                        updatePart = "UPDATE Parts SET RefillAmount = " + partValue + " WHERE PartID = " + partIter.ToString() + ";" ;
                        update = new SqlCommand(updatePart, connection,transaction);
                        update.ExecuteNonQuery();
                        partIter++;
                    }
                    transaction.Commit();
                }
                catch 
                {
                    result = false;
                    transaction.Rollback();
                }
            }
            return result;
        }

        /*
        * METHOD	: updateBins
        * DESCRIPTION	:
        * Adds or updates the bins in the bin table to match the information given.
        * PARAMETERS	:
        * DataSet data: The dataset that contains the information for the config table.
        * RETURNS	:
        * bool : True if succesful and false if not.
        */
        internal bool updateBins(DataSet data)
        {

            data.Tables.Add("WorkToBin");
            data.Tables["WorkToBin"].Columns.Add("WorkID");
            data.Tables["WorkToBin"].Columns.Add("BinID");

            bool result = true;

            int loopParts = 1;
            int binID = 1;
            string partQuantity = "";

            foreach (DataRow configRow in data.Tables["ConfigTable"].Rows)
            {
                while (loopParts <=6)
                {
                    //Adds workstationID and BinID
                    data.Tables["WorkToBin"].Rows.Add(configRow.ItemArray[0], binID);
                    //Gets the quantity of the part
                    partQuantity = data.Tables["Parts"].Rows[loopParts - 1].ItemArray[2].ToString();
                    //Adds information to bins
                    data.Tables["Bins"].Rows.Add(binID,loopParts,partQuantity);

                    binID++;
                    loopParts++;
                }
                loopParts = 1;
            }


            string conString = valid.readAppSettings("conString");
            string searchCommand = "";
            string updateCommand = "";
            SqlCommand search;
            SqlCommand update;

            using (SqlConnection connection  = new SqlConnection(conString))
            {
                connection.Open();
                SqlTransaction transaction = connection.BeginTransaction();

                try 
                {
                    foreach (DataRow binRow in data.Tables["Bins"].Rows)
                    {
                        searchCommand = "SELECT * FROM Bins WHERE BinID = " + binRow[0] + ";";
                        search = new SqlCommand(searchCommand, connection,transaction);
                        SqlDataReader reader = search.ExecuteReader();

                        if (!reader.Read())
                        {
                            updateCommand = "INSERT INTO Bins " +
                                "VALUES (" + binRow.ItemArray[0] + "," + binRow.ItemArray[1] +
                                "," + binRow.ItemArray[2] + ");";
                        }
                        else
                        {
                            updateCommand = "UPDATE Bins SET PartID = " + binRow.ItemArray[1] + 
                                ", Quantity = " + binRow.ItemArray[2] + "WHERE BinID = " + 
                                binRow.ItemArray[0] + ";";
                        }
                        reader.Close();
                        update = new SqlCommand(updateCommand, connection,transaction);
                        update.ExecuteNonQuery();
                    }
                    transaction.Commit();
                }
                catch 
                {
                    transaction.Rollback();
                    result = false;
                }
            }
            return result;
        }

        /*
        * METHOD	: updateEmployees
        * DESCRIPTION	:
        * Adds or updates the employees in the employee table to match the information given.
        * PARAMETERS	:
        * DataSet data: The dataset that contains the information for the config table.
        * RETURNS	:
        * bool : true if success false if failure.
        */
        internal bool updateEmployees(DataSet data)
        {
            bool result = true;

            int empID = 1;
            string fName = "Bot";

            
            data.Tables.Add("workToEmp");
            data.Tables["workToEmp"].Columns.Add("workID");
            data.Tables["workToEmp"].Columns.Add("empID");


            foreach (DataRow configRow in data.Tables["ConfigTable"].Rows)
            {
                data.Tables["workToEmp"].Rows.Add(configRow.ItemArray[0],empID);

                data.Tables["Employees"].Rows.Add(empID, configRow.ItemArray[3], fName, empID);

                empID++;
            }

            string conString = valid.readAppSettings("conString");
            string searchCommand = "";
            string updateCommand = "";
            SqlCommand search;
            SqlCommand update;

            using (SqlConnection connection = new SqlConnection(conString))
            {
                connection.Open();
                SqlTransaction transaction = connection.BeginTransaction();
                try 
                {
                    foreach (DataRow empRow in data.Tables["Employees"].Rows)
                    {
                        searchCommand = "SELECT * FROM Employees WHERE EmployeeID = " + empRow[0] + ";";
                        search = new SqlCommand(searchCommand, connection, transaction);
                        SqlDataReader reader = search.ExecuteReader();

                        if (!reader.Read())
                        {
                            updateCommand = "INSERT INTO Employees " +
                                "VALUES (" + empRow.ItemArray[0] + ",'" + empRow.ItemArray[1] +
                                "','" + empRow.ItemArray[2] + "','" + empRow.ItemArray[3] + "');";
                        }
                        else
                        {
                            updateCommand = "UPDATE Employees SET EmployeeType = '" + empRow.ItemArray[1] +
                                "', FirstName = '" + empRow.ItemArray[2] + "', LastName = '" + 
                                empRow.ItemArray[3] + "' WHERE EmployeeID = " +
                                empRow.ItemArray[0] + ";";
                        }
                        reader.Close();
                        update = new SqlCommand(updateCommand, connection, transaction);
                        update.ExecuteNonQuery();
                    }
                    transaction.Commit();
                }
                catch 
                {
                    transaction.Rollback();
                    result = false;
                }

            }
            return result;
        }

        /*
        * METHOD	: updateWorkstations
        * DESCRIPTION	:
        * Updates the workstation table on the SQL server with the appropriate information
        * PARAMETERS	:
        * DataSet data : The dataset with the appropriate data to fill in the workstation table
        * RETURNS	:
        * bool : True if success or false if failure
        */
        internal bool updateWorkstations(DataSet data)
        {
            bool result = true;
            int binIncrement = 0;
            string[] binIDs = new string[6];
            string employeeID = "";
            bool found = false;


            foreach (DataRow configRow in data.Tables["ConfigTable"].Rows)
            {
                binIncrement = 0;
                employeeID = "";
                binIDs = new string[6];
                found = false;

                //Gets all bin ids
                foreach (DataRow binRow in data.Tables["WorkToBin"].Rows)
                {
                    if (configRow.ItemArray[0].ToString() == binRow.ItemArray[0].ToString() && !found)
                    {
                        binIDs[binIncrement] = binRow.ItemArray[1].ToString();
                        binIncrement++;
                        if (binIncrement > 6)
                        {
                            found = true;
                        }
                    }
                }
                
                found = false;

                //gets employeeID
                foreach (DataRow empRow in data.Tables["workToEmp"].Rows)
                {
                    if (configRow.ItemArray[0].ToString() == empRow.ItemArray[0].ToString() && !found)
                    {
                        employeeID = empRow.ItemArray[1].ToString();
                        found = true;
                    }
                }


                data.Tables["Workstation"].Rows.Add(configRow.ItemArray[0], employeeID, binIDs[0],
                    binIDs[1], binIDs[2], binIDs[3], binIDs[4], binIDs[5],0,0);
            }

            string conString = valid.readAppSettings("conString");
            string searchCommand = "";
            string updateCommand = "";
            SqlCommand search;
            SqlCommand update;

            using (SqlConnection connection = new SqlConnection(conString))
            {
                connection.Open();
                SqlTransaction transaction = connection.BeginTransaction();
                try 
                {
                    foreach (DataRow workRow in data.Tables["Workstation"].Rows)
                    {
                        searchCommand = "SELECT * FROM Workstation WHERE WorkstationID = " + workRow[0] + ";";
                        search = new SqlCommand(searchCommand, connection, transaction);
                        SqlDataReader reader = search.ExecuteReader();

                        if (!reader.Read())
                        {
                            updateCommand = "INSERT INTO Workstation " +
                                "VALUES (" + workRow.ItemArray[0] + "," + workRow.ItemArray[1] + "," +
                                workRow.ItemArray[2] + "," + workRow.ItemArray[3] + "," +
                                workRow.ItemArray[4] + "," + workRow.ItemArray[5] + "," +
                                workRow.ItemArray[6] + "," + workRow.ItemArray[7] + "," +
                                workRow.ItemArray[8] + "," + workRow.ItemArray[9] + ");";
                        }
                        else
                        {
                            updateCommand = "UPDATE Workstation SET EmployeeID = " + workRow.ItemArray[1] +
                                ", HarnessBinID = " + workRow.ItemArray[2] + ", ReflectorBinID = " +
                                workRow.ItemArray[3] + ", HousingBinID = " + workRow.ItemArray[4] + 
                                ", LensBinID = " + workRow.ItemArray[5] + ", BulbBinID = " + 
                                workRow.ItemArray[6] + ", BezelBinID = " + workRow.ItemArray[7] +
                                ", OrdersComplete = " + workRow.ItemArray[8] + ", OrdersFailed = " +
                                workRow.ItemArray[9] + "WHERE WorkstationID = " + workRow.ItemArray[0] + ";";
                        }
                        reader.Close();
                        update = new SqlCommand(updateCommand, connection, transaction);
                        update.ExecuteNonQuery();
                    }
                    transaction.Commit();
                }
                catch 
                {
                    transaction.Rollback();
                    result = false;
                }
            }
            return result;
        }
    }//END OF CLASS
}
