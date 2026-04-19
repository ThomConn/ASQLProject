using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Timers;
using System.Windows.Forms;

namespace Assembly_Line_Kanban
{
    public partial class AssemblyLine : Form
    {
        private static System.Timers.Timer checkTimer;
        public AssemblyLine()
        {
            InitializeComponent();
            populatePage();
            setUp();
            SetTimer();
        }

        private void SetTimer()
        {
            // Create a timer with a one second interval.
            checkTimer = new System.Timers.Timer(1000);
            // Hook up the Elapsed event for the timer. 
            checkTimer.Elapsed += OnTimedEvent;
            checkTimer.AutoReset = true;
            checkTimer.Enabled = true;
            checkTimer.SynchronizingObject = this;
        }

        private void OnTimedEvent(object source, ElapsedEventArgs e)
        {
            populatePage();
        }

        internal void populatePage()
        {
            sqlClass sql = new sqlClass();

            sql.getData();
            sql.getComplete();
            sql.getFailed();

            Storage.ordersTotal = Storage.ordersComplete + Storage.ordersFailed;

            TotalOrdersLabel.Text = Storage.ordersTotal.ToString();
            OrdersCompleteLabel.Text = Storage.ordersTotal.ToString();
            OrdersFailedLabel.Text = Storage.ordersFailed.ToString();
        }

        internal void setUp()
        {
            AssemblyView.DataSource = Storage.assemblyLine;
            AssemblyView.Columns["WorkstationID"].HeaderText = "Workstation Number";
            AssemblyView.Columns["OrdersComplete"].HeaderText = "Orders Completed";
            AssemblyView.Columns["OrdersFailed"].HeaderText = "Orders Failed";
        }

    }
}
