using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Workstation_Andon
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            FillBox();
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





    }
}
