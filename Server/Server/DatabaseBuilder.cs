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



       
    }
}
