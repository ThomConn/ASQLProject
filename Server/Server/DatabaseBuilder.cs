/*
* FILE 		: DatabaseBuilder.cs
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
    * NAME		: DatabaseBuilder
    * Purpose 	: To build and fill in the DataSet that will store the information from the sql database.
    */
    internal class DatabaseBuilder
    {
        Validation valid = new Validation();
        /*
        * METHOD	: buildDatabase
        * DESCRIPTION	:
        * Gets all the information from the SQL Server database.
        * PARAMETERS	:
        * None
        * RETURNS	:
        * DataSet : The Dataset with all the tables loaded on it.
        */
        internal DataSet buildDatabase()
        {
            DataSet dataBase = new("Database");
            string[] tableNames = { "Parts", "EmployeeTypes", "Bins", "Employees", "Workstation",
                "ConfigTable" };

            foreach (string tableName in tableNames)
            {
                if (valid.doesTableExist(tableName))
                {
                    dataBase = getTable(dataBase, tableName);
                }
            }
            return dataBase;
        }//END OF BUILD DATABASE

        /*
        * METHOD	: getTable
        * DESCRIPTION	:
        * Loads a specific table to the dataset.
        * PARAMETERS	:
        * DataSet ogDataSet : The original dataset that the table needs to be added to
        * string tableName : The name of the table to add
        * RETURNS	:
        * DataSet : The original dataset with the added table
        */
        internal DataSet getTable(DataSet ogDataSet,string tableName)
        {
            DataSet dataSet = ogDataSet;
            string getInfo = "SELECT * FROM " + tableName + ";";

            try 
            {
                string conString = valid.readAppSettings("conString");

                using (SqlConnection connection = new SqlConnection(conString))
                {
                    connection.Open();
                    SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(getInfo, connection);
                    sqlDataAdapter.Fill(dataSet, tableName);
                }
            }
            catch 
            { 
                //ERROR
            }

            return dataSet;
        }

        /*
        * METHOD	: updateTables
        * DESCRIPTION	:
        * Updates the local tables.
        * PARAMETERS	:
        * Dataset dataBase : The database you want updated.
        * RETURNS	:
        * None
        */
        internal void updateTables(DataSet dataBase)
        {
            makeEmployees(dataBase);
            makeBins(dataBase);
            fillWorkstation(dataBase);
        }

        /*
        * METHOD	: makeEmployees
        * DESCRIPTION	:
        * Creates a local EmployeeTable from the config Table information
        * PARAMETERS	:
        * DataSet data : The dataset that contains the config table and will contain the 
        * employee table.
        * RETURNS	:
        * None
        */
        internal void makeEmployees(DataSet data)
        {
            int employeeID = data.Tables["Employees"].Rows.Count;
            DataTable bufferEmp = new DataTable("bufferEmp");
            bufferEmp.Columns.Add("WorkstationID");
            bufferEmp.Columns.Add("EmployeeID");
            employeeID++;
            
            foreach (DataRow row in data.Tables["ConfigTable"].Rows)
            {
                data.Tables["Employees"].Rows.Add(employeeID, row.ItemArray[3],"Bot",employeeID.ToString());
                bufferEmp.Rows.Add(row.ItemArray[0], employeeID);
                employeeID++;
            }
            data.Tables.Add(bufferEmp);
        }

        /*
        * METHOD	: makeBins
        * DESCRIPTION	:
        * Creates a local BinTable from the config Table information
        * PARAMETERS	:
        * DataSet data : The dataset that contains the config table and will contain the 
        * bin table.
        * RETURNS	:
        * None
        */
        internal void makeBins(DataSet data)
        {
            int binID = data.Tables["Bins"].Rows.Count;
            binID++;
            DataTable bufferBins = new DataTable("bufferBins");
            bufferBins.Columns.Add("WorkstationID");
            bufferBins.Columns.Add("BinID");
            
            foreach (DataRow configRow in data.Tables["ConfigTable"].Rows)
            {
                foreach (DataRow partsRow in data.Tables["Parts"].Rows)
                {
                    data.Tables["Bins"].Rows.Add(binID, partsRow.ItemArray[0], partsRow.ItemArray[2]);
                    bufferBins.Rows.Add(configRow.ItemArray[0], binID);
                    binID++;
                }
            }
            data.Tables.Add(bufferBins);
        }
        /*
        * METHOD	: fillWorkstation
        * DESCRIPTION	:
        * Creates a local WorkstationTable from the config Table information
        * PARAMETERS	:
        * DataSet data : The dataset that contains the config table and will contain the 
        * workstation table.
        * RETURNS	:
        * None
        */
        internal void fillWorkstation(DataSet data)
        {
            string[] rowNew = new string[10];
            int rowI = 2;

            foreach (DataRow empRow in data.Tables["bufferEmp"].Rows)
            {
                rowNew[0] = empRow.ItemArray[0].ToString();
                rowNew[1] = empRow.ItemArray[1].ToString();

                foreach (DataRow binRow in data.Tables["bufferBins"].Rows)
                {
                    if (binRow.ItemArray[0].ToString() == rowNew[0])
                    {
                        rowNew[rowI++] = binRow.ItemArray[1].ToString();
                    }
                }
                //Fills in order completed and orders failed
                rowNew[rowI++] = "0";
                rowNew[rowI++] = "0";
                rowI = 2;
                data.Tables["Workstation"].Rows.Add(rowNew);
            }

        }
    }
}
