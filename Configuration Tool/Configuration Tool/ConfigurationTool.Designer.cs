using System.Data;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Configuration_Tool
{
    partial class ConfigurationTool
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            WorkstationGrid = new DataGridView();
            serverBox = new TextBox();
            dbBox = new TextBox();
            label3 = new Label();
            label4 = new Label();
            ConnectButton = new Button();
            saveButton = new Button();
            errorBox = new Label();
            helpButton = new Button();
            EmpHelp = new Label();
            ((System.ComponentModel.ISupportInitialize)WorkstationGrid).BeginInit();
            SuspendLayout();
            // 
            // WorkstationGrid
            // 
            WorkstationGrid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            WorkstationGrid.Enabled = false;
            WorkstationGrid.Location = new Point(12, 111);
            WorkstationGrid.Name = "WorkstationGrid";
            WorkstationGrid.RowHeadersWidth = 62;
            WorkstationGrid.Size = new Size(1563, 327);
            WorkstationGrid.TabIndex = 0;
            WorkstationGrid.DataError += WorkstationGrid_DataError;
            // 
            // serverBox
            // 
            serverBox.Location = new Point(12, 43);
            serverBox.Name = "serverBox";
            serverBox.Size = new Size(296, 31);
            serverBox.TabIndex = 5;
            serverBox.Text = "localhost\\SQLEXPRESS";
            // 
            // dbBox
            // 
            dbBox.Location = new Point(314, 43);
            dbBox.Name = "dbBox";
            dbBox.Size = new Size(276, 31);
            dbBox.TabIndex = 6;
            dbBox.Text = "FogLampAssemblyCT";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(12, 15);
            label3.Name = "label3";
            label3.Size = new Size(61, 25);
            label3.TabIndex = 7;
            label3.Text = "Server";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(314, 15);
            label4.Name = "label4";
            label4.Size = new Size(86, 25);
            label4.TabIndex = 8;
            label4.Text = "Database";
            // 
            // ConnectButton
            // 
            ConnectButton.Location = new Point(596, 40);
            ConnectButton.Name = "ConnectButton";
            ConnectButton.Size = new Size(112, 34);
            ConnectButton.TabIndex = 9;
            ConnectButton.Text = "Connect";
            ConnectButton.UseVisualStyleBackColor = true;
            ConnectButton.Click += ConnectButton_Click;
            // 
            // saveButton
            // 
            saveButton.Enabled = false;
            saveButton.Location = new Point(714, 41);
            saveButton.Name = "saveButton";
            saveButton.Size = new Size(188, 34);
            saveButton.TabIndex = 10;
            saveButton.Text = "Save to config table";
            saveButton.UseVisualStyleBackColor = true;
            saveButton.Click += saveButton_Click;
            // 
            // errorBox
            // 
            errorBox.AutoSize = true;
            errorBox.ForeColor = Color.DarkRed;
            errorBox.Location = new Point(12, 83);
            errorBox.Name = "errorBox";
            errorBox.Size = new Size(0, 25);
            errorBox.TabIndex = 11;
            // 
            // helpButton
            // 
            helpButton.Location = new Point(1336, 41);
            helpButton.Name = "helpButton";
            helpButton.Size = new Size(238, 34);
            helpButton.TabIndex = 12;
            helpButton.Text = "HELP";
            helpButton.UseVisualStyleBackColor = true;
            helpButton.Click += helpButton_Click;
            // 
            // EmpHelp
            // 
            EmpHelp.AutoSize = true;
            EmpHelp.Location = new Point(1027, 25);
            EmpHelp.Name = "EmpHelp";
            EmpHelp.Size = new Size(236, 50);
            EmpHelp.TabIndex = 13;
            EmpHelp.Text = "Acceptable Employee Types:\r\nRookie, Normal, Super";
            EmpHelp.Visible = false;
            // 
            // ConfigurationTool
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1586, 450);
            Controls.Add(EmpHelp);
            Controls.Add(helpButton);
            Controls.Add(errorBox);
            Controls.Add(saveButton);
            Controls.Add(ConnectButton);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(dbBox);
            Controls.Add(serverBox);
            Controls.Add(WorkstationGrid);
            Name = "ConfigurationTool";
            Text = "Configuration Tool";
            ((System.ComponentModel.ISupportInitialize)WorkstationGrid).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        private void WorkstationGrid_DataError(object sender, DataGridViewDataErrorEventArgs e)
        {
            MessageBox.Show("Error Wrong Data Type Please Fix.");
        }

        #endregion

        private DataGridView WorkstationGrid;
        private TextBox serverBox;
        private TextBox dbBox;
        private Label label3;
        private Label label4;
        private Button ConnectButton;
        private Button saveButton;
        private Label errorBox;
        private Button helpButton;
        private Label EmpHelp;
    }
}
