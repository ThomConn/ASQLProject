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

namespace Workstation_Andon
{
    public partial class Form1 : Form
    {
        private static System.Timers.Timer checkTimer;
        public Form1()
        {
            InitializeComponent();
            FillBox();
            getMaxProgress();
        }

        internal void FillBox()
        {
            SqlClass sql = new SqlClass();
            string[] workstationIDs = sql.gotWorkstations();

            foreach (string Id in workstationIDs)
            {
                workstationIDBox.Items.Add(Id);
            }
        }

        private void getMaxProgress()
        {
            SqlClass sql = new SqlClass();
            int partNum = 1;
            const int maxPartID = 6;
            int buffer = 0;

            while (partNum <= maxPartID)
            {
                buffer = sql.maxAmount(partNum);

                if (buffer > 0)
                {
                    switch (partNum)
                    {
                        case 1:
                            HarnessBar.Maximum = buffer;
                            break;
                        case 2:
                            ReflectorBar.Maximum = buffer;
                            break;
                        case 3:
                            HousingBar.Maximum = buffer;
                            break;
                        case 4:
                            LensBar.Maximum = buffer;
                            break;
                        case 5:
                            BulbBar.Maximum = buffer;
                            break;
                        case 6:
                            BezelBar.Maximum = buffer;
                            break;
                        default:
                            break;
                    }
                }
                partNum++;
            }
        } //END OF GET MAX PROGRESS

        private void connectButton_Click(object sender, EventArgs e)
        {
            
            if (workstationIDBox.Text != "")
            {
                SqlClass sql = new SqlClass();
                //Deactivates the ability to choose a workstation
                workstationIDBox.Enabled = false;
                connectButton.Enabled = false;
                //Sets up the UI to properly display.
                HarnessLight.BackColor = Color.Black;
                ReflectorLight.BackColor = Color.Black;
                HousingLight.BackColor = Color.Black;
                LensLight.BackColor = Color.Black;
                BulbLight.BackColor = Color.Black;
                BezelLight.BackColor = Color.Black;
                workstationNumLabel.Text = "WORKSTATION: " + workstationIDBox.Text;
                //Gets ID and loads the value into the bars
                sql.getBinID(int.Parse(workstationIDBox.Text));
                populateBars();

                SetTimer();
                
            }
        }//END OF CONNECTION BUTTON CLICK

        private void populateBars()
        {
            SqlClass sql = new SqlClass();

            int buffer = 0;

            buffer = sql.currentAmount(Storage.HarnessID);
            if (buffer >= 0)
            {
                HarnessBar.Value = buffer;
                HarnessAmount.Text = buffer.ToString();
            }

            if (buffer <= 5 && HarnessLight.BackColor != Color.Red)
            {
                HarnessLight.BackColor = Color.Red;
            }
            else if (buffer > 5 && HarnessLight.BackColor != Color.Black)
            {
                HarnessLight.BackColor = Color.Black;
            }

            buffer = sql.currentAmount(Storage.ReflectorID);
            if (buffer >= 0)
            {
                ReflectorBar.Value = buffer;
                ReflectorAmount.Text = buffer.ToString();
            }

            if (buffer <= 5 && ReflectorLight.BackColor != Color.Red)
            {
                ReflectorLight.BackColor = Color.Red;
            }
            else if (buffer > 5 && ReflectorLight.BackColor != Color.Black)
            {
                ReflectorLight.BackColor = Color.Black;
            }

            buffer = sql.currentAmount(Storage.HousingID);
            if (buffer >= 0)
            {
                HousingBar.Value = buffer;
                HousingAmount.Text = buffer.ToString();
            }

            if (buffer <= 5 && HousingLight.BackColor != Color.Red)
            {
                HousingLight.BackColor = Color.Red;
            }
            else if (buffer > 5 && HousingLight.BackColor != Color.Black)
            {
                HousingLight.BackColor = Color.Black;
            }

            buffer = sql.currentAmount(Storage.LensID);
            if (buffer >= 0)
            {
                LensBar.Value = buffer;
                LensAmount.Text = buffer.ToString();
            }

            if (buffer <= 5 && LensLight.BackColor != Color.Red)
            {
                LensLight.BackColor = Color.Red;
            }
            else if (buffer > 5 && LensLight.BackColor != Color.Black)
            {
                LensLight.BackColor = Color.Black;
            }

            buffer = sql.currentAmount(Storage.BulbID);
            if (buffer >= 0)
            {
                BulbBar.Value = buffer;
                BulbAmount.Text = buffer.ToString();
            }

            if (buffer <= 5 && BulbLight.BackColor != Color.Red)
            {
                BulbLight.BackColor = Color.Red;
            }
            else if (buffer > 5 && BulbLight.BackColor != Color.Black)
            {
                BulbLight.BackColor = Color.Black;
            }

            buffer = sql.currentAmount(Storage.BezelID);
            if (buffer >= 0)
            {
                BezelBar.Value = buffer;
                BezelAmount.Text = buffer.ToString();
            }

            if (buffer <= 5 && BezelLight.BackColor != Color.Red)
            {
                BezelLight.BackColor = Color.Red;
            }
            else if (buffer > 5 && BezelLight.BackColor != Color.Black)
            {
                BezelLight.BackColor = Color.Black;
            }


        }// END OF POPULATE BARS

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
            populateBars();
        }


    }
}


//Every Timer
//-Check on the current amount of each bin
// -Update the progress bars
// -If below 5 trigger the refill light