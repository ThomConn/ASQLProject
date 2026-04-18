namespace Workstation_Andon
{
    partial class Form1
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.workstationIDBox = new System.Windows.Forms.ComboBox();
            this.label2 = new System.Windows.Forms.Label();
            this.connectButton = new System.Windows.Forms.Button();
            this.workstationNumLabel = new System.Windows.Forms.Label();
            this.HarnessBar = new System.Windows.Forms.ProgressBar();
            this.ReflectorBar = new System.Windows.Forms.ProgressBar();
            this.HousingBar = new System.Windows.Forms.ProgressBar();
            this.LensBar = new System.Windows.Forms.ProgressBar();
            this.BulbBar = new System.Windows.Forms.ProgressBar();
            this.BezelBar = new System.Windows.Forms.ProgressBar();
            this.HarnessLabel = new System.Windows.Forms.Label();
            this.ReflectorLabel = new System.Windows.Forms.Label();
            this.HousingLabel = new System.Windows.Forms.Label();
            this.LensLabel = new System.Windows.Forms.Label();
            this.BulbLabel = new System.Windows.Forms.Label();
            this.BezelLabel = new System.Windows.Forms.Label();
            this.RefillLabel = new System.Windows.Forms.Label();
            this.HarnessLight = new System.Windows.Forms.Label();
            this.ReflectorLight = new System.Windows.Forms.Label();
            this.HousingLight = new System.Windows.Forms.Label();
            this.LensLight = new System.Windows.Forms.Label();
            this.BulbLight = new System.Windows.Forms.Label();
            this.BezelLight = new System.Windows.Forms.Label();
            this.HarnessAmount = new System.Windows.Forms.Label();
            this.ReflectorAmount = new System.Windows.Forms.Label();
            this.HousingAmount = new System.Windows.Forms.Label();
            this.LensAmount = new System.Windows.Forms.Label();
            this.BulbAmount = new System.Windows.Forms.Label();
            this.BezelAmount = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // workstationIDBox
            // 
            this.workstationIDBox.FormattingEnabled = true;
            this.workstationIDBox.Location = new System.Drawing.Point(133, 19);
            this.workstationIDBox.Name = "workstationIDBox";
            this.workstationIDBox.Size = new System.Drawing.Size(167, 28);
            this.workstationIDBox.TabIndex = 3;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(12, 22);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(115, 20);
            this.label2.TabIndex = 4;
            this.label2.Text = "Workstation ID";
            // 
            // connectButton
            // 
            this.connectButton.Location = new System.Drawing.Point(306, 13);
            this.connectButton.Name = "connectButton";
            this.connectButton.Size = new System.Drawing.Size(275, 39);
            this.connectButton.TabIndex = 5;
            this.connectButton.Text = "CONNECT TO WORKSTATION";
            this.connectButton.UseVisualStyleBackColor = true;
            this.connectButton.Click += new System.EventHandler(this.connectButton_Click);
            // 
            // workstationNumLabel
            // 
            this.workstationNumLabel.AutoSize = true;
            this.workstationNumLabel.Location = new System.Drawing.Point(205, 98);
            this.workstationNumLabel.Name = "workstationNumLabel";
            this.workstationNumLabel.Size = new System.Drawing.Size(147, 20);
            this.workstationNumLabel.TabIndex = 6;
            this.workstationNumLabel.Text = "WORKSTATION : #";
            // 
            // HarnessBar
            // 
            this.HarnessBar.Location = new System.Drawing.Point(89, 132);
            this.HarnessBar.Name = "HarnessBar";
            this.HarnessBar.Size = new System.Drawing.Size(372, 23);
            this.HarnessBar.TabIndex = 8;
            // 
            // ReflectorBar
            // 
            this.ReflectorBar.Location = new System.Drawing.Point(89, 161);
            this.ReflectorBar.Name = "ReflectorBar";
            this.ReflectorBar.Size = new System.Drawing.Size(372, 23);
            this.ReflectorBar.TabIndex = 9;
            // 
            // HousingBar
            // 
            this.HousingBar.Location = new System.Drawing.Point(89, 190);
            this.HousingBar.Name = "HousingBar";
            this.HousingBar.Size = new System.Drawing.Size(372, 23);
            this.HousingBar.TabIndex = 10;
            // 
            // LensBar
            // 
            this.LensBar.Location = new System.Drawing.Point(89, 219);
            this.LensBar.Name = "LensBar";
            this.LensBar.Size = new System.Drawing.Size(372, 23);
            this.LensBar.TabIndex = 11;
            // 
            // BulbBar
            // 
            this.BulbBar.Location = new System.Drawing.Point(89, 248);
            this.BulbBar.Name = "BulbBar";
            this.BulbBar.Size = new System.Drawing.Size(372, 23);
            this.BulbBar.TabIndex = 12;
            // 
            // BezelBar
            // 
            this.BezelBar.Location = new System.Drawing.Point(89, 277);
            this.BezelBar.Name = "BezelBar";
            this.BezelBar.Size = new System.Drawing.Size(372, 23);
            this.BezelBar.TabIndex = 13;
            // 
            // HarnessLabel
            // 
            this.HarnessLabel.AutoSize = true;
            this.HarnessLabel.Location = new System.Drawing.Point(12, 132);
            this.HarnessLabel.Name = "HarnessLabel";
            this.HarnessLabel.Size = new System.Drawing.Size(69, 20);
            this.HarnessLabel.TabIndex = 14;
            this.HarnessLabel.Text = "Harness";
            // 
            // ReflectorLabel
            // 
            this.ReflectorLabel.AutoSize = true;
            this.ReflectorLabel.Location = new System.Drawing.Point(12, 161);
            this.ReflectorLabel.Name = "ReflectorLabel";
            this.ReflectorLabel.Size = new System.Drawing.Size(74, 20);
            this.ReflectorLabel.TabIndex = 15;
            this.ReflectorLabel.Text = "Reflector";
            // 
            // HousingLabel
            // 
            this.HousingLabel.AutoSize = true;
            this.HousingLabel.Location = new System.Drawing.Point(12, 190);
            this.HousingLabel.Name = "HousingLabel";
            this.HousingLabel.Size = new System.Drawing.Size(68, 20);
            this.HousingLabel.TabIndex = 16;
            this.HousingLabel.Text = "Housing";
            // 
            // LensLabel
            // 
            this.LensLabel.AutoSize = true;
            this.LensLabel.Location = new System.Drawing.Point(12, 219);
            this.LensLabel.Name = "LensLabel";
            this.LensLabel.Size = new System.Drawing.Size(44, 20);
            this.LensLabel.TabIndex = 17;
            this.LensLabel.Text = "Lens";
            // 
            // BulbLabel
            // 
            this.BulbLabel.AutoSize = true;
            this.BulbLabel.Location = new System.Drawing.Point(12, 248);
            this.BulbLabel.Name = "BulbLabel";
            this.BulbLabel.Size = new System.Drawing.Size(41, 20);
            this.BulbLabel.TabIndex = 18;
            this.BulbLabel.Text = "Bulb";
            // 
            // BezelLabel
            // 
            this.BezelLabel.AutoSize = true;
            this.BezelLabel.Location = new System.Drawing.Point(12, 277);
            this.BezelLabel.Name = "BezelLabel";
            this.BezelLabel.Size = new System.Drawing.Size(49, 20);
            this.BezelLabel.TabIndex = 19;
            this.BezelLabel.Text = "Bezel";
            // 
            // RefillLabel
            // 
            this.RefillLabel.AutoSize = true;
            this.RefillLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.RefillLabel.Location = new System.Drawing.Point(510, 98);
            this.RefillLabel.Name = "RefillLabel";
            this.RefillLabel.Size = new System.Drawing.Size(71, 20);
            this.RefillLabel.TabIndex = 20;
            this.RefillLabel.Text = "REFILL";
            // 
            // HarnessLight
            // 
            this.HarnessLight.AutoSize = true;
            this.HarnessLight.BackColor = System.Drawing.Color.Red;
            this.HarnessLight.Location = new System.Drawing.Point(512, 132);
            this.HarnessLight.Name = "HarnessLight";
            this.HarnessLight.Size = new System.Drawing.Size(69, 20);
            this.HarnessLight.TabIndex = 21;
            this.HarnessLight.Text = "               ";
            // 
            // ReflectorLight
            // 
            this.ReflectorLight.AutoSize = true;
            this.ReflectorLight.BackColor = System.Drawing.Color.Red;
            this.ReflectorLight.Location = new System.Drawing.Point(512, 161);
            this.ReflectorLight.Name = "ReflectorLight";
            this.ReflectorLight.Size = new System.Drawing.Size(69, 20);
            this.ReflectorLight.TabIndex = 22;
            this.ReflectorLight.Text = "               ";
            // 
            // HousingLight
            // 
            this.HousingLight.AutoSize = true;
            this.HousingLight.BackColor = System.Drawing.Color.Red;
            this.HousingLight.Location = new System.Drawing.Point(512, 190);
            this.HousingLight.Name = "HousingLight";
            this.HousingLight.Size = new System.Drawing.Size(69, 20);
            this.HousingLight.TabIndex = 23;
            this.HousingLight.Text = "               ";
            // 
            // LensLight
            // 
            this.LensLight.AutoSize = true;
            this.LensLight.BackColor = System.Drawing.Color.Red;
            this.LensLight.Location = new System.Drawing.Point(512, 219);
            this.LensLight.Name = "LensLight";
            this.LensLight.Size = new System.Drawing.Size(69, 20);
            this.LensLight.TabIndex = 24;
            this.LensLight.Text = "               ";
            // 
            // BulbLight
            // 
            this.BulbLight.AutoSize = true;
            this.BulbLight.BackColor = System.Drawing.Color.Red;
            this.BulbLight.Location = new System.Drawing.Point(512, 251);
            this.BulbLight.Name = "BulbLight";
            this.BulbLight.Size = new System.Drawing.Size(69, 20);
            this.BulbLight.TabIndex = 25;
            this.BulbLight.Text = "               ";
            // 
            // BezelLight
            // 
            this.BezelLight.AutoSize = true;
            this.BezelLight.BackColor = System.Drawing.Color.Red;
            this.BezelLight.Location = new System.Drawing.Point(512, 280);
            this.BezelLight.Name = "BezelLight";
            this.BezelLight.Size = new System.Drawing.Size(69, 20);
            this.BezelLight.TabIndex = 26;
            this.BezelLight.Text = "               ";
            // 
            // HarnessAmount
            // 
            this.HarnessAmount.AutoSize = true;
            this.HarnessAmount.Location = new System.Drawing.Point(467, 132);
            this.HarnessAmount.Name = "HarnessAmount";
            this.HarnessAmount.Size = new System.Drawing.Size(36, 20);
            this.HarnessAmount.TabIndex = 27;
            this.HarnessAmount.Text = "###";
            // 
            // ReflectorAmount
            // 
            this.ReflectorAmount.AutoSize = true;
            this.ReflectorAmount.Location = new System.Drawing.Point(467, 161);
            this.ReflectorAmount.Name = "ReflectorAmount";
            this.ReflectorAmount.Size = new System.Drawing.Size(36, 20);
            this.ReflectorAmount.TabIndex = 28;
            this.ReflectorAmount.Text = "###";
            // 
            // HousingAmount
            // 
            this.HousingAmount.AutoSize = true;
            this.HousingAmount.Location = new System.Drawing.Point(467, 190);
            this.HousingAmount.Name = "HousingAmount";
            this.HousingAmount.Size = new System.Drawing.Size(36, 20);
            this.HousingAmount.TabIndex = 29;
            this.HousingAmount.Text = "###";
            // 
            // LensAmount
            // 
            this.LensAmount.AutoSize = true;
            this.LensAmount.Location = new System.Drawing.Point(467, 219);
            this.LensAmount.Name = "LensAmount";
            this.LensAmount.Size = new System.Drawing.Size(36, 20);
            this.LensAmount.TabIndex = 30;
            this.LensAmount.Text = "###";
            // 
            // BulbAmount
            // 
            this.BulbAmount.AutoSize = true;
            this.BulbAmount.Location = new System.Drawing.Point(467, 248);
            this.BulbAmount.Name = "BulbAmount";
            this.BulbAmount.Size = new System.Drawing.Size(36, 20);
            this.BulbAmount.TabIndex = 31;
            this.BulbAmount.Text = "###";
            // 
            // BezelAmount
            // 
            this.BezelAmount.AutoSize = true;
            this.BezelAmount.Location = new System.Drawing.Point(467, 277);
            this.BezelAmount.Name = "BezelAmount";
            this.BezelAmount.Size = new System.Drawing.Size(36, 20);
            this.BezelAmount.TabIndex = 32;
            this.BezelAmount.Text = "###";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(611, 348);
            this.Controls.Add(this.BezelAmount);
            this.Controls.Add(this.BulbAmount);
            this.Controls.Add(this.LensAmount);
            this.Controls.Add(this.HousingAmount);
            this.Controls.Add(this.ReflectorAmount);
            this.Controls.Add(this.HarnessAmount);
            this.Controls.Add(this.BezelLight);
            this.Controls.Add(this.BulbLight);
            this.Controls.Add(this.LensLight);
            this.Controls.Add(this.HousingLight);
            this.Controls.Add(this.ReflectorLight);
            this.Controls.Add(this.HarnessLight);
            this.Controls.Add(this.RefillLabel);
            this.Controls.Add(this.BezelLabel);
            this.Controls.Add(this.BulbLabel);
            this.Controls.Add(this.LensLabel);
            this.Controls.Add(this.HousingLabel);
            this.Controls.Add(this.ReflectorLabel);
            this.Controls.Add(this.HarnessLabel);
            this.Controls.Add(this.BezelBar);
            this.Controls.Add(this.BulbBar);
            this.Controls.Add(this.LensBar);
            this.Controls.Add(this.HousingBar);
            this.Controls.Add(this.ReflectorBar);
            this.Controls.Add(this.HarnessBar);
            this.Controls.Add(this.workstationNumLabel);
            this.Controls.Add(this.connectButton);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.workstationIDBox);
            this.Name = "Form1";
            this.Text = "Workstation";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.ComboBox workstationIDBox;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Button connectButton;
        private System.Windows.Forms.Label workstationNumLabel;
        private System.Windows.Forms.ProgressBar HarnessBar;
        private System.Windows.Forms.ProgressBar ReflectorBar;
        private System.Windows.Forms.ProgressBar HousingBar;
        private System.Windows.Forms.ProgressBar LensBar;
        private System.Windows.Forms.ProgressBar BulbBar;
        private System.Windows.Forms.ProgressBar BezelBar;
        private System.Windows.Forms.Label HarnessLabel;
        private System.Windows.Forms.Label ReflectorLabel;
        private System.Windows.Forms.Label HousingLabel;
        private System.Windows.Forms.Label LensLabel;
        private System.Windows.Forms.Label BulbLabel;
        private System.Windows.Forms.Label BezelLabel;
        private System.Windows.Forms.Label RefillLabel;
        private System.Windows.Forms.Label HarnessLight;
        private System.Windows.Forms.Label ReflectorLight;
        private System.Windows.Forms.Label HousingLight;
        private System.Windows.Forms.Label LensLight;
        private System.Windows.Forms.Label BulbLight;
        private System.Windows.Forms.Label BezelLight;
        private System.Windows.Forms.Label HarnessAmount;
        private System.Windows.Forms.Label ReflectorAmount;
        private System.Windows.Forms.Label HousingAmount;
        private System.Windows.Forms.Label LensAmount;
        private System.Windows.Forms.Label BulbAmount;
        private System.Windows.Forms.Label BezelAmount;
    }
}

