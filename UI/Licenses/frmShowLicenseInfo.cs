using BL;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace UI.Licenses
{
    public partial class frmShowLicenseInfo : Form
    {
        private int _LicenseID;

        private clsLicense _License;
        public frmShowLicenseInfo(int LicenseID)
        {
            InitializeComponent();
            _LicenseID = LicenseID;
            ctrlDriverLicenseInfo1.LoadData(LicenseID);


        }
        public frmShowLicenseInfo(clsLicense license)
        {
            InitializeComponent();
            _License = license;
            ctrlDriverLicenseInfo1.LoadData(license);

        }



        private void btnClose_Click_1(object sender, EventArgs e)
        {
            this.Close();
        }


        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {

        }
    }
}
