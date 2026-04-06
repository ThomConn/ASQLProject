using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Transactions;
using Microsoft.Data.SqlClient;
using System.Configuration;

namespace RunnerApp
{
    internal class Sql
    {
        
        internal void refillBoxes()
        {
            string SQLServerName = ConfigurationManager.AppSettings["SQLConnection"];
            string connectionString = "Data Source=" + SQLServerName + ";Initial Catalog=FogLampAssemblyCT;" +
                "Integrated Security=True;Persist Security Info=False;Pooling=False;" +
                "MultipleActiveResultSets=False;Encrypt=True;TrustServerCertificate=True;Command Timeout=0";


            SqlCommand getRefill;
            SqlCommand getQuant;
            SqlCommand updateQuant;
            string refill;
            string quant;
            int total;
            bool error = false;
            List<string> empty = new List<string> ();

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();
                SqlTransaction transaction = connection.BeginTransaction();
                try 
                {
                    foreach (string bin in Storage.binId) 
                    {
                        getRefill = new SqlCommand("SELECT RefillAmount FROM Parts Inner Join Bins ON Bins.PartID = Parts.PartID WHERE Bins.BinID = " + bin + ";",connection,transaction);

                        SqlDataReader reader = getRefill.ExecuteReader();
                        reader.Read();
                        refill = reader.GetInt32(0).ToString();
                        reader.Close();

                        getQuant = new SqlCommand("SELECT Quantity FROM Bins WHERE BinID = " + bin + ";",connection,transaction);
                        reader = getQuant.ExecuteReader();
                        reader.Read();
                        quant = reader.GetInt32(0).ToString();
                        reader.Close();

                        total = Int32.Parse(refill) + Int32.Parse(quant);
                        updateQuant = new SqlCommand(
                            "UPDATE Bins SET Quantity = " + total.ToString() + " Where BinID = " + bin + ";",
                            connection,transaction);

                        updateQuant.ExecuteNonQuery();
                    }
                    transaction.Commit();
                }
                catch 
                {
                    //ERROR
                    error = true;
                    transaction.Rollback();
                }
            }

            if (!error)
            {
                Storage.binId.Clear();
            }
            
        }//END OF REFILL BOX









    }
}
