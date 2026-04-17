using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Data.SqlClient;
using System.Configuration;


namespace Workstation_Andon
{
    internal class SqlClass
    {

        internal string[] gotWorkstations ()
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








    }
}
