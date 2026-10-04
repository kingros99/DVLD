using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Net.Http.Headers;
using System.Text;
using System.Windows.Forms;

namespace UI.Licenses
{
    public partial class frmShowPersonLicenseHistory : Form
    {
        int personID;

        public frmShowPersonLicenseHistory(int personid)
        {
            InitializeComponent();
            this.personID = personid;
        }

        private void frmShowPersonLicenseHistory_Load(object sender, EventArgs e)
        {
            ctrlDriverLicenses2.LoadDataPersonID(personID);
            ctrlPersonCardWithFilter1.LoadPersonData(personID);
            ctrlPersonCardWithFilter1.EnableFilter(false);
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
