/*
* FILE 		: SqlClass.cs
* PROJECT 	: Advanced SQL Project
* PROGRAMMER 	: Connar Thompson
* FIRST VERSION : 2026-04-19
*/
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;
using Microsoft.Data.SqlClient;

namespace WorkstationSim
{
    /*
    * NAME		: SqlClass
    * Purpose 	: Stores all the methods for communicating with the sql server.
    */
    internal class SqlClass
    {
        /*
        * METHOD	: getStorageInfo
        * DESCRIPTION	:
        * Gets the information to run the workstation Simulation
        * PARAMETERS	:
        * None
        * RETURNS	:
        * None
        */
        internal void getStorageInfo()
        {
            string getInfo = "SELECT * FROM Workstation WHERE WorkstationID = " + Storage.workstationID.ToString() + ";";
            string getEmpInfo = "";
            string SQLServerName = ConfigurationManager.AppSettings["SQLConnection"];
            string connectionString = "Data Source=" + SQLServerName + ";Initial Catalog=FogLampAssemblyCT;" +
                "Integrated Security=True;Persist Security Info=False;Pooling=False;" +
                "MultipleActiveResultSets=False;Encrypt=True;TrustServerCertificate=True;Command Timeout=0";

            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();
                    SqlDataAdapter infoGet = new SqlDataAdapter(getInfo, connection);
                    DataSet data = new DataSet();

                    infoGet.Fill(data, "Workstation");

                    foreach (DataRow row in data.Tables["Workstation"].Rows)
                    {
                        int.TryParse(row.ItemArray[1].ToString(), out Storage.employeeID);
                        int.TryParse(row.ItemArray[2].ToString(), out Storage.harnessBinID);
                        int.TryParse(row.ItemArray[3].ToString(), out Storage.reflectorBinID);
                        int.TryParse(row.ItemArray[4].ToString(), out Storage.housingBinID);
                        int.TryParse(row.ItemArray[5].ToString(), out Storage.lensBinID);
                        int.TryParse(row.ItemArray[6].ToString(), out Storage.bulbBinID);
                        int.TryParse(row.ItemArray[7].ToString(), out Storage.bezelBinID);
                    }

                    getEmpInfo = "SELECT * FROM EmployeeTypes " +
                        "INNER JOIN Employees ON Employees.EmployeeType = EmployeeTypes.EmployeeType" +
                        " WHERE Employees.EmployeeID = " + Storage.employeeID.ToString() + ";";

                    infoGet = new SqlDataAdapter(getEmpInfo,connection);
                    infoGet.Fill(data, "EmployeeTypes");

                    foreach (DataRow empRow in data.Tables["EmployeeTypes"].Rows)
                    {
                        Storage.employeeType = empRow.ItemArray[0].ToString();
                        int.TryParse(empRow.ItemArray[1].ToString(), out Storage.avgBuildTime);
                        int.TryParse(empRow.ItemArray[2].ToString(), out Storage.skillVariance);
                        int.TryParse(empRow.ItemArray[3].ToString(), out Storage.defectRate);
                        //Puts it into the proper percentage.
                        if (Storage.employeeType == "Rookie")
                        {
                            Storage.skillVariance = 100 + Storage.skillVariance;
                            Storage.skillVariance = Storage.skillVariance / 100;
                            Storage.actualBuildTime = Storage.avgBuildTime * Storage.skillVariance;
                        }
                        else if (Storage.employeeType == "Super")
                        {
                            Storage.skillVariance = 100 - Storage.skillVariance;
                            Storage.skillVariance = Storage.skillVariance / 100;
                            Storage.actualBuildTime = Storage.avgBuildTime * Storage.skillVariance;
                        }
                        else
                        {
                            //Will look into doing the +-10% if I have time but because they average out
                            // I am just leaving like this for now.
                            Storage.skillVariance = 1;
                            Storage.actualBuildTime = Storage.avgBuildTime * Storage.skillVariance;
                        }


                        string getTimeInfo = "SELECT * FROM ConfigTable WHERE WorkstationID = " + 
                            Storage.workstationID+";";
                        infoGet = new SqlDataAdapter(getTimeInfo, connection);
                        infoGet.Fill(data, "ConfigTable");

                        foreach (DataRow timeRow in data.Tables["ConfigTable"].Rows)
                        {
                            int.TryParse(timeRow.ItemArray[1].ToString(), out Storage.hours);
                            int.TryParse(timeRow.ItemArray[2].ToString(), out Storage.minutes);
                            Storage.timeLeft = (Storage.hours * 60) + Storage.minutes;
                        }



                    }

                }
            }
            catch
            {

            }

        }//END OF GET STORAGE INFO

        /*
        * METHOD	: checkBuild
        * DESCRIPTION	:
        * The sim logic for if something has been built.
        * PARAMETERS	:
        * None
        * RETURNS	:
        * None
        */
        internal void checkBuild()
        {
            bool passTest = true;
            if (Storage.timeLeft > 0)
            {
                //Upkeep
                Storage.timeLeft--;
                Storage.timeCoin += 60;

                //A bin was marked as empty and needs to check if it has been refilled.
                if (Storage.emptyBin)
                {
                    Storage.emptyBin = checkBinQuantity();
                }
                else
                {
                    while (Storage.timeCoin >= Storage.actualBuildTime)
                    {
                        if (removeOne())
                        {
                            updateOrders();
                            //Removes the build time
                            Storage.timeCoin -= Storage.actualBuildTime;
                        }
                        else
                        {
                            break;
                        }
                    }
                }
                needRefills();
            }
        }//END OF CHEKC BUILD

        /*
        * METHOD	: chcekBinQuantity
        * DESCRIPTION	:
        * Gets the amount of parts in each bin currently.
        * PARAMETERS	:
        * None
        * RETURNS	:
        * Bool : True if works and false if doesn't.
        */
        internal bool checkBinQuantity()
        {
            string SQLServerName = ConfigurationManager.AppSettings["SQLConnection"];
            string connectionString = "Data Source=" + SQLServerName + ";Initial Catalog=FogLampAssemblyCT;" +
                "Integrated Security=True;Persist Security Info=False;Pooling=False;" +
                "MultipleActiveResultSets=False;Encrypt=True;TrustServerCertificate=True;Command Timeout=0";
            SqlCommand checkCommand;
            bool result = false;
            string[] binIds = { Storage.harnessBinID.ToString(), Storage.reflectorBinID.ToString(),
            Storage.housingBinID.ToString(), Storage.lensBinID.ToString(),
            Storage.bulbBinID.ToString(), Storage.bezelBinID.ToString() };
            string buffer = "";

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();
                try 
                {
                    foreach (string bin in binIds)
                    {
                        checkCommand = new SqlCommand("SELECT Quantity FROM Bins WHERE BinID = " + bin + 
                            ";",connection);

                        SqlDataReader reader = checkCommand.ExecuteReader();
                        reader.Read();
                        buffer = reader.GetInt32(0).ToString();
                        reader.Close();
                        int.TryParse(buffer, out int value);

                        if (value <= 0)
                        {
                            result = true;
                        }
                    }
                }
                catch 
                {
                    //ERROR
                }
            }
            return result;
        }//END OF ...

        /*
        * METHOD	: removeOne
        * DESCRIPTION	:
        * Removes 1 part from each bins quantity.
        * PARAMETERS	:
        * None
        * RETURNS	:
        * Bool : True if okay, false if failed.
        */
        internal bool removeOne()
        {
            bool result = true;

            string SQLServerName = ConfigurationManager.AppSettings["SQLConnection"];
            string connectionString = "Data Source=" + SQLServerName + ";Initial Catalog=FogLampAssemblyCT;" +
                "Integrated Security=True;Persist Security Info=False;Pooling=False;" +
                "MultipleActiveResultSets=False;Encrypt=True;TrustServerCertificate=True;Command Timeout=0";
            string[] binIds = { Storage.harnessBinID.ToString(), Storage.reflectorBinID.ToString(),
            Storage.housingBinID.ToString(), Storage.lensBinID.ToString(),
            Storage.bulbBinID.ToString(), Storage.bezelBinID.ToString() };
            SqlCommand checkCommand;
            SqlCommand updateCommand;
            string buffer;
            int binIter = 0;

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();
                SqlTransaction transaction = connection.BeginTransaction();
                try 
                {
                    foreach (string bin in binIds)
                    {
                        checkCommand = new SqlCommand("SELECT Quantity FROM Bins WHERE BinID = " + bin + ";",connection,transaction);
                        SqlDataReader reader = checkCommand.ExecuteReader();
                        reader.Read();
                        buffer = reader.GetInt32(0).ToString();
                        reader.Close();
                        int.TryParse (buffer, out int value);
                        value -= 1;

                        updateCommand = new SqlCommand("UPDATE Bins SET Quantity = " + value + 
                            " WHERE BinID = " + bin + ";",connection,transaction);

                        updateCommand.ExecuteNonQuery();

                        //Used to store the values to be checked if they need to be refilled.
                        switch (binIter)
                        {
                            case 0:
                                Storage.harnessLastValue = value;
                                break;
                            case 1:
                                Storage.reflectorLastValue = value;
                                break;
                            case 2:
                                Storage.housingLastValue = value;
                                break;
                            case 3:
                                Storage.lensLastValue = value;
                                break;
                            case 4:
                                Storage.bulbLastValue = value;
                                break;
                            case 5:
                                Storage.bezelLastValue = value;
                                break;
                            default:
                                break;
                        }
                        binIter++;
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
        }//END OF removeOne

        /*
        * METHOD	: updateOrders
        * DESCRIPTION	:
        * Runs the formula to see if the lamp was built correctly and then updates the workstation
        * on the sql server with if it was a success or fail.
        * PARAMETERS	:
        * None
        * RETURNS	:
        * None
        */
        internal void updateOrders()
        {
            Random rand = new Random();
            bool buildSuccess = true;
            string selectWhat;
            string commandWhat;
            int build = rand.Next(1, 10001);
            
            if (build <= Storage.defectRate)
            {
                buildSuccess = false;
            }

            if (buildSuccess)
            {
                selectWhat = "SELECT OrdersComplete FROM Workstation WHERE WorkstationID = " +
                    Storage.workstationID + ";";
            }
            else
            {
                selectWhat = "SELECT OrdersFailed FROM Workstation WHERE WorkstationID = " +
                    Storage.workstationID + ";";
            }


            string SQLServerName = ConfigurationManager.AppSettings["SQLConnection"];
            string connectionString = "Data Source=" + SQLServerName + ";Initial Catalog=FogLampAssemblyCT;" +
                "Integrated Security=True;Persist Security Info=False;Pooling=False;" +
                "MultipleActiveResultSets=False;Encrypt=True;TrustServerCertificate=True;Command Timeout=0";
            string buffer = "";


            using(SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();
                SqlTransaction transaction = connection.BeginTransaction();
                try 
                {
                    SqlCommand select = new SqlCommand(selectWhat, connection,transaction);
                    SqlDataReader reader = select.ExecuteReader();
                    reader.Read();
                    buffer = reader.GetInt32(0).ToString();
                    reader.Close();
                    int.TryParse(buffer, out int value);
                    value += 1;

                    if (buildSuccess)
                    {
                        commandWhat = "UPDATE Workstation SET OrdersComplete = " + value + 
                            " WHERE WorkstationID = " + Storage.workstationID + ";";
                    }
                    else
                    {
                        commandWhat = "UPDATE Workstation SET OrdersFailed = " + value +
                            " WHERE WorkstationID = " + Storage.workstationID + ";";
                    }

                    SqlCommand update = new SqlCommand(commandWhat,connection,transaction);
                    update.ExecuteNonQuery();
                    transaction.Commit();
                }
                catch 
                {
                    transaction.Rollback();
                }
            }
        }//END OF updateOrders

        /*
        * METHOD	: needRefills
        * DESCRIPTION	:
        * This handles the logic to check if it needs a refill or not.
        * PARAMETERS	:
        * None
        * RETURNS	:
        * None
        */
        internal static async Task needRefills()
        {
            int iterator = 0;
            Storage.refillIds = new string[6];

            while (iterator < 6)
            {
                switch (iterator)
                {
                    case 0:
                        //Already set to need refill.
                        if (Storage.harnessRefill)
                        {
                            if (Storage.harnessLastValue > 5)
                            {
                                Storage.harnessTempStorage = Storage.harnessLastValue;
                                Storage.harnessRefill = false;
                            }
                        }
                        //Needs to check if needs refill
                        else
                        {
                            if (Storage.harnessLastValue <= 5 && Storage.harnessTempStorage > 5)
                            {
                                await Commands.callRefill(Storage.harnessBinID);
                                Storage.harnessTempStorage = Storage.harnessLastValue;
                                Storage.harnessRefill = true;
                            }
                        }
                        if (Storage.harnessLastValue <=0)
                        {
                            Storage.emptyBin = true;
                        }
                            break;
                    case 1:
                        //Already set to need refill.
                        if (Storage.reflectorRefill)
                        {
                            if (Storage.reflectorLastValue > 5)
                            {
                                Storage.reflectorTempStorage = Storage.reflectorLastValue;
                                Storage.reflectorRefill = false;
                            }
                        }
                        //Needs to check if needs refill
                        else
                        {
                            if (Storage.reflectorLastValue <= 5 && Storage.reflectorTempStorage > 5)
                            {
                                await Commands.callRefill(Storage.reflectorBinID);
                                Storage.reflectorTempStorage = Storage.reflectorLastValue;
                                Storage.reflectorRefill = true;
                            }
                        }
                        if (Storage.reflectorLastValue <= 0)
                        {
                            Storage.emptyBin = true;
                        }
                        break;
                    case 2:
                        //Already set to need refill.
                        if (Storage.housingRefill)
                        {
                            if (Storage.housingLastValue > 5)
                            {
                                Storage.housingTempStorage = Storage.housingLastValue;
                                Storage.housingRefill = false;
                            }
                        }
                        //Needs to check if needs refill
                        else
                        {
                            if (Storage.housingLastValue <= 5 && Storage.housingTempStorage > 5)
                            {
                                await Commands.callRefill(Storage.housingBinID);
                                Storage.housingTempStorage = Storage.housingLastValue;
                                Storage.housingRefill = true;
                            }
                        }
                        if (Storage.housingLastValue <= 0)
                        {
                            Storage.emptyBin = true;
                        }
                        break;
                    case 3:
                        //Already set to need refill.
                        if (Storage.lensRefill)
                        {
                            if (Storage.lensLastValue > 5)
                            {
                                Storage.lensTempStorage = Storage.lensLastValue;
                                Storage.lensRefill = false;
                            }
                        }
                        //Needs to check if needs refill
                        else
                        {
                            if (Storage.lensLastValue <= 5 && Storage.lensTempStorage > 5)
                            {
                                await Commands.callRefill(Storage.lensBinID);
                                Storage.lensTempStorage = Storage.lensLastValue;
                                Storage.lensRefill = true;
                            }
                        }
                        if (Storage.lensLastValue <= 0)
                        {
                            Storage.emptyBin = true;
                        }
                        break;
                    case 4:
                        //Already set to need refill.
                        if (Storage.bulbRefill)
                        {
                            if (Storage.bulbLastValue > 5)
                            {
                                Storage.bulbTempStorage = Storage.bulbLastValue;
                                Storage.bulbRefill = false;
                            }
                        }
                        //Needs to check if needs refill
                        else
                        {
                            if (Storage.bulbLastValue <= 5 && Storage.bulbTempStorage > 5)
                            {
                                await Commands.callRefill(Storage.bulbBinID);
                                Storage.bulbTempStorage = Storage.bulbLastValue;
                                Storage.bulbRefill = true;
                            }
                        }
                        if (Storage.bulbLastValue <= 0)
                        {
                            Storage.emptyBin = true;
                        }
                        break;
                    case 5:
                        //Already set to need refill.
                        if (Storage.bezelRefill)
                        {
                            if (Storage.bezelLastValue > 5)
                            {
                                Storage.bezelTempStorage = Storage.bezelLastValue;
                                Storage.bezelRefill = false;
                            }
                        }
                        //Needs to check if needs refill
                        else
                        {
                            if (Storage.bezelLastValue <= 5 && Storage.bezelTempStorage > 5)
                            {
                                await Commands.callRefill(Storage.bezelBinID);
                                Storage.bezelTempStorage = Storage.bezelLastValue;
                                Storage.bezelRefill = true;
                            }
                        }
                        if (Storage.bezelLastValue <= 0)
                        {
                            Storage.emptyBin = true;
                        }
                        break;
                    default: 
                        break;
                }
                iterator++;
            }
        }
    }
}
