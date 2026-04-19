using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Data.SqlClient;
using System.Configuration;

namespace Assembly_Line_Kanban
{
    internal class sqlClass
    {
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
