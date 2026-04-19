/*
* FILE 		: AssemblyLine.cs
* PROJECT 	: Advanced SQL Project
* PROGRAMMER 	: Connar Thompson
* FIRST VERSION : 2026-04-19
*/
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
    /*
    * NAME		: AssemblyLine
    * Purpose 	: To display the information about the assembly line.
    */
    public partial class AssemblyLine : Form
    {
        private static System.Timers.Timer checkTimer;

        /*
        * METHOD	: AssemblyLine
        * DESCRIPTION	:
        * Handles the initialization of the Assembly Line Form.
        * PARAMETERS	:
        * None
        * RETURNS	:
        * None
        */
        public AssemblyLine()
        {
            InitializeComponent();
            populatePage();
            setUp();
            SetTimer();
        }

        /*
        * METHOD	: SetTimer
        * DESCRIPTION	:
        * Sets up a timer to refresh the display with new information.
        * PARAMETERS	:
        * None
        * RETURNS	:
        * None
        * Timer Info gotten from:
        * https://learn.microsoft.com/en-us/dotnet/api/system.timers.timer?view=net-10.0
        */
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

        /*
        * METHOD	: OnTimedEvent
        * DESCRIPTION	:
        * This is called when the timer is set off
        * PARAMETERS	:
        * None
        * RETURNS	:
        * None
        */
        private void OnTimedEvent(object source, ElapsedEventArgs e)
        {
            populatePage();
        }

        /*
        * METHOD	: populatePage
        * DESCRIPTION	:
        * Calls to get the information needed to display and then loads it to the page.
        * PARAMETERS	:
        * None
        * RETURNS	:
        * None
        */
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

        /*
        * METHOD	: setUp
        * DESCRIPTION	:
        * Sets up the page so it displays information properly.
        * PARAMETERS	:
        * None
        * RETURNS	:
        * None
        */
        internal void setUp()
        {
            AssemblyView.DataSource = Storage.assemblyLine;
            AssemblyView.Columns["WorkstationID"].HeaderText = "Workstation Number";
            AssemblyView.Columns["OrdersComplete"].HeaderText = "Orders Completed";
            AssemblyView.Columns["OrdersFailed"].HeaderText = "Orders Failed";
        }
    }
}
