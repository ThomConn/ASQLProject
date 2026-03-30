/*
* FILE 		: Form1.cs
* PROJECT 	: Advanced SQL Project : Milestone 1
* PROGRAMMER 	: Connar Thompson
* FIRST VERSION : 2026-03-20
*/
using Microsoft.Data.SqlClient;
using System.Data;
using System.Data.Common;
using System.Text;
using System.Threading.Channels;
using System.Transactions;

namespace Configuration_Tool
{
    /*
    * NAME		: ConfigurationTool
    * Purpose 	: Contains all the Form changing elements and logic behind the editing of the 
    * Config Table.
    */
    public partial class ConfigurationTool : Form
    {
        DataTable configTable;
        DataTable oldTable;
        public ConfigurationTool()
        {
            InitializeComponent();
        }
        /*
        * METHOD	: ConnectButton_Click
        * DESCRIPTION	:
        * Triggerd by the user clicking the connect button. Calls all logic to make sure it can connect
        * to DB and loading it in.
        * PARAMETERS	:
        * None
        * RETURNS	:
        * None
        */
        private void ConnectButton_Click(object sender, EventArgs e)
        {
            if (serverBox.Text == "" || dbBox.Text == "")
            {
                if (serverBox.Text == "")
                {
                    errorBox.Text = "You must put a server to connect to.";
                }
                else
                {
                    errorBox.Text = "You must put a database to connect to.";
                }
            }
            else
            {
                errorBox.Text = "";
                if (testConnection(serverBox.Text, dbBox.Text))
                {
                    if (LoadData())
                    {
                        serverBox.Enabled = false;
                        dbBox.Enabled = false;
                        ConnectButton.Enabled = false;
                        saveButton.Enabled = true;
                        WorkstationGrid.Enabled = true;
                        EmpHelp.Visible = true;
                    }
                }
                else
                {
                    errorBox.Text = "Could not connect to database ensure information is correct.";
                }
            }
        }
        /*
        * METHOD	: saveButton_Click
        * DESCRIPTION	:
        * Calls the saveData Method to save the data to the table.
        * PARAMETERS	:
        * None
        * RETURNS	:
        * None
        */
        private void saveButton_Click(object sender, EventArgs e)
        {
            saveData();
        }
        /*
        * METHOD	: LoadData
        * DESCRIPTION	:
        * Gets the data from the ConfigTable and loads it into the grid.
        * PARAMETERS	:
        * None
        * RETURNS	:
        * bool : true if data loaded, false if failure.
        */
        private bool LoadData()
        {
            bool loadYa = true;
            string connection = makeConnectionString(serverBox.Text, dbBox.Text);
            string selectData = "SELECT * FROM ConfigTable;";
            configTable = new DataTable();
            oldTable = new DataTable();

            try
            {
                using (SqlConnection con = new SqlConnection(connection))
                {
                    con.Open();
                    SqlDataAdapter adapter = new SqlDataAdapter(selectData, con);

                    adapter.Fill(configTable);
                    adapter.Fill(oldTable);

                    WorkstationGrid.DataSource = configTable;
                    formatGrid();
                }
            }
            catch
            {
                errorBox.Text = "Error loading data into the grid.";
                loadYa = false;
            }
            return loadYa;
        }
        /*
        * METHOD	: formatGrid
        * DESCRIPTION	:
        * Formats the loaded Columns to have appropriate names.
        * PARAMETERS	:
        * None
        * RETURNS	:
        * None
        */
        private void formatGrid()
        {
            WorkstationGrid.Columns["WorkstationID"].HeaderText = "Workstation Number";
            WorkstationGrid.Columns["WorkHours"].HeaderText = "Work Time (Hours)";
            WorkstationGrid.Columns["WorkMinutes"].HeaderText = "Work Time (Minutes)";
            WorkstationGrid.Columns["EmployeeType"].HeaderText = "Employee Type";
            WorkstationGrid.Columns["HarnessQuant"].HeaderText = "Harness Quantity";
            WorkstationGrid.Columns["ReflectorQuant"].HeaderText = "Reflector Quantity";
            WorkstationGrid.Columns["HousingQuant"].HeaderText = "Housing Quantity";
            WorkstationGrid.Columns["LensQuant"].HeaderText = "Lens Quantity";
            WorkstationGrid.Columns["BulbQuant"].HeaderText = "Bulb Quantity";
            WorkstationGrid.Columns["BezelQuant"].HeaderText = "Bezel Quantity";
        }
        /*
        * METHOD	: saveData
        * DESCRIPTION	:
        * Runs the logic to check if anything needs to be saved and handels it appropriatly.
        * PARAMETERS	:
        * None
        * RETURNS	:
        * None
        */
        private void saveData()
        {
            string connection = makeConnectionString(serverBox.Text, dbBox.Text);
            DataTable additions = ((DataTable)WorkstationGrid.DataSource).GetChanges(DataRowState.Added);
            DataTable changes = ((DataTable)WorkstationGrid.DataSource).GetChanges(DataRowState.Modified);
            DataTable deleted = ((DataTable)WorkstationGrid.DataSource).GetChanges(DataRowState.Deleted);
            bool rowFound = false;

            errorBox.Text = "";

            using (SqlConnection con = new SqlConnection(connection))
            {
                con.Open();
                SqlTransaction saveChanges = con.BeginTransaction();
                SqlCommand updateConfig = new SqlCommand();
                SqlCommand insertConfig = new SqlCommand();
                SqlCommand deleteConfig = new SqlCommand();
                SqlDataAdapter adapter = new SqlDataAdapter();
                try
                {
                    if (additions != null)
                    {
                        foreach (DataRow row in additions.Rows)
                        {
                            //Add row to system.
                            string insertCommand =
                            "INSERT INTO ConfigTable " +
                            "VALUES ("
                            + row.ItemArray[0] + "," + row.ItemArray[1] + ","
                            + row.ItemArray[2] + ",'" + row.ItemArray[3] + "',"
                            + row.ItemArray[4] + "," + row.ItemArray[5] + ","
                            + row.ItemArray[6] + "," + row.ItemArray[7] + ","
                            + row.ItemArray[8] + "," + row.ItemArray[9] + ");";

                            insertConfig = new SqlCommand(insertCommand, con, saveChanges);

                            insertConfig.ExecuteNonQuery();
                        }
                    }
                    if (changes != null)
                    {
                        //Updates the db
                        foreach (DataRow row in changes.Rows)
                        {
                            string updateCommand =
                                "UPDATE ConfigTable "
                                + "SET WorkstationID = '" + row.ItemArray[0]
                                + "', WorkHours = '" + row.ItemArray[1]
                                + "', WorkMinutes = '" + row.ItemArray[2]
                                + "', EmployeeType = '" + row.ItemArray[3]
                                + "', HarnessQuant = '" + row.ItemArray[4]
                                + "', ReflectorQuant = '" + row.ItemArray[5]
                                + "', HousingQuant = '" + row.ItemArray[6]
                                + "', LensQuant = '" + row.ItemArray[7]
                                + "', BulbQuant = '" + row.ItemArray[8]
                                + "', BezelQuant = '" + row.ItemArray[9]
                                + "' WHERE WorkstationID = " + row.ItemArray[0];

                            updateConfig = new SqlCommand(updateCommand, con, saveChanges);

                            updateConfig.ExecuteNonQuery();
                        }
                    }
                    if (deleted != null)
                    {
                        bool deleteMe = true;
                        foreach (DataRow row in deleted.Rows)
                        {
                            object toDelete = row[0,DataRowVersion.Original];
                            if (changes != null)
                            {
                                foreach (DataRow changeRow in changes.Rows)
                                {
                                    if (changeRow.ItemArray[0].ToString == toDelete.ToString)
                                    {
                                        deleteMe = false;
                                    }
                                }
                            }
                            if (deleteMe && additions != null)
                            {
                                foreach (DataRow addRow in additions.Rows)
                                {
                                    if (addRow.ItemArray[0].ToString == toDelete.ToString)
                                    {
                                        deleteMe = false;
                                    }
                                }
                            }
                            if (deleteMe)
                            {
                                string deleteCommand = "DELETE FROM ConfigTable" +
                                    " WHERE WorkstationID = " + toDelete +";";

                                insertConfig = new SqlCommand(deleteCommand, con, saveChanges);

                                insertConfig.ExecuteNonQuery();
                            }
                        }
                    }

                    oldTable = configTable;
                    saveChanges.Commit();
                }
                catch
                {
                    saveChanges.Rollback();
                    errorBox.Text = "Error saving";
                }
            }
        }
        /*
        * METHOD	: makeConnectionString
        * DESCRIPTION	:
        * Builds the connection string from what the user input.
        * PARAMETERS	:
        * string server : The server info from user
        * string database : The Database info from user
        * RETURNS	:
        * string : The complete connection string
        */
        private string makeConnectionString(string server, string database)
        {
            return "Server=" + server + ";Database=" + database +
                ";Integrated Security=true;TrustServerCertificate=true;";
        }
        /*
        * METHOD	: testConnection
        * DESCRIPTION	:
        * Tries to connect using the information the user input.
        * PARAMETERS	:
        * string server : The server info from user
        * string database : The Database info from user
        * RETURNS	:
        * bool : If the connection worked true.
        */
        private bool testConnection(string server, string database)
        {
            string connection = makeConnectionString(server, database);

            try
            {
                using (SqlConnection con = new SqlConnection(connection))
                {
                    con.Open();
                }
            }
            catch
            {
                return false;
            }
            return true;
        }
        /*
        * METHOD	: helpButton_Click
        * DESCRIPTION	:
        * Brings up the help page to give you info.
        * PARAMETERS	:
        * None
        * RETURNS	:
        * None
        */
        private void helpButton_Click(object sender, EventArgs e)
        {
            HelpForm help = new HelpForm();

            help.Show();

        }
    }
}