namespace Assembly_Line_Kanban
{
    partial class AssemblyLine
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
            this.AssemblyView = new System.Windows.Forms.DataGridView();
            this.label1 = new System.Windows.Forms.Label();
            this.TotalOrdersLabel = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.OrdersCompleteLabel = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.OrdersFailedLabel = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.AssemblyView)).BeginInit();
            this.SuspendLayout();
            // 
            // AssemblyView
            // 
            this.AssemblyView.AllowUserToAddRows = false;
            this.AssemblyView.AllowUserToDeleteRows = false;
            this.AssemblyView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.AssemblyView.Location = new System.Drawing.Point(12, 12);
            this.AssemblyView.Name = "AssemblyView";
            this.AssemblyView.ReadOnly = true;
            this.AssemblyView.RowHeadersWidth = 62;
            this.AssemblyView.RowTemplate.Height = 28;
            this.AssemblyView.Size = new System.Drawing.Size(542, 426);
            this.AssemblyView.TabIndex = 0;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(629, 85);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(100, 20);
            this.label1.TabIndex = 1;
            this.label1.Text = "Total Orders:";
            // 
            // TotalOrdersLabel
            // 
            this.TotalOrdersLabel.AutoSize = true;
            this.TotalOrdersLabel.Location = new System.Drawing.Point(659, 126);
            this.TotalOrdersLabel.Name = "TotalOrdersLabel";
            this.TotalOrdersLabel.Size = new System.Drawing.Size(36, 20);
            this.TotalOrdersLabel.TabIndex = 2;
            this.TotalOrdersLabel.Text = "###";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(608, 166);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(142, 20);
            this.label3.TabIndex = 3;
            this.label3.Text = "Orders Completed:";
            // 
            // OrdersCompleteLabel
            // 
            this.OrdersCompleteLabel.AutoSize = true;
            this.OrdersCompleteLabel.Location = new System.Drawing.Point(659, 208);
            this.OrdersCompleteLabel.Name = "OrdersCompleteLabel";
            this.OrdersCompleteLabel.Size = new System.Drawing.Size(36, 20);
            this.OrdersCompleteLabel.TabIndex = 4;
            this.OrdersCompleteLabel.Text = "###";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(629, 254);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(108, 20);
            this.label5.TabIndex = 5;
            this.label5.Text = "Orders Failed:";
            // 
            // OrdersFailedLabel
            // 
            this.OrdersFailedLabel.AutoSize = true;
            this.OrdersFailedLabel.Location = new System.Drawing.Point(659, 300);
            this.OrdersFailedLabel.Name = "OrdersFailedLabel";
            this.OrdersFailedLabel.Size = new System.Drawing.Size(36, 20);
            this.OrdersFailedLabel.TabIndex = 6;
            this.OrdersFailedLabel.Text = "###";
            // 
            // AssemblyLine
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.OrdersFailedLabel);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.OrdersCompleteLabel);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.TotalOrdersLabel);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.AssemblyView);
            this.Name = "AssemblyLine";
            this.Text = "Assembly Line";
            ((System.ComponentModel.ISupportInitialize)(this.AssemblyView)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView AssemblyView;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label TotalOrdersLabel;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label OrdersCompleteLabel;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label OrdersFailedLabel;
    }
}

