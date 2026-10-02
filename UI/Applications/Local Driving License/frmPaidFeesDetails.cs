using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace UI.Applications.Local_Driving_License
{
    public partial class frmPaidFeesDetails : Form
    {
        public frmPaidFeesDetails(int localapplicationID)
        {
            InitializeComponent();
            ctrlLocalApplicationFeesDetails1.LoadData(localapplicationID);
        }

        private void frmPaidFeesDetails_Load(object sender, EventArgs e)
        {

        }
    }
}
