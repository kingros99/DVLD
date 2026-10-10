using BL;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using UI.Applications.Release_Detained_License;

namespace UI.Licenses
{
    public partial class frmManageDetainedLicenses : Form
    {
        DataTable dtDetainedLicenses;
        public frmManageDetainedLicenses()
        {
            InitializeComponent();
            LoadData();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        public void LoadData()
        {
            cbFilterBy.SelectedIndex = 0;
            txtFilterValue.Visible = false;
            dtDetainedLicenses = clsDetainedLicense.GetAllDetainedLicense();
            dgvDetainedLicenses.DataSource = dtDetainedLicenses;
            lblTotalRecords.Text = dtDetainedLicenses.Rows.Count.ToString();
        }

        private void btnReleaseDetainedLicense_Click(object sender, EventArgs e)
        {
            frmReleaseDetainedLicenseApplication frm = new frmReleaseDetainedLicenseApplication();
            frm.Update += (sender, e) => { LoadData(); };
            frm.MdiParent = this.MdiParent;
            frm.Show();
        }

        private void btnDetainLicense_Click(object sender, EventArgs e)
        {
            frmDetainLicenseApplication frm = new frmDetainLicenseApplication();
            frm.Update += (sender, e) => { LoadData(); };// to load update
            frm.MdiParent = this.MdiParent;
            frm.Show();
        }

        private void txtFilterValue_TextChanged(object sender, EventArgs e)
        {

        }

        private void cbFilterBy_SelectedIndexChanged(object sender, EventArgs e)
        {
        
        }

        private void cbIsReleased_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void PesonDetailsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var NationalNo = dgvDetainedLicenses.CurrentRow.Cells["N.No"].Value;
            frmShowPersonLicenseHistory frm = new frmShowPersonLicenseHistory(clsPerson.GetPersonByNatinalNo((string)NationalNo).ID);
            frm.MdiParent = this.MdiParent;
            frm.Show();
        }

        private void showDetailsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var LicenseID = dgvDetainedLicenses.CurrentRow.Cells["L.ID"].Value;
            frmShowLicenseInfo frm = new frmShowLicenseInfo((int)LicenseID);
            frm.MdiParent = this.MdiParent;
            frm.Show();
        }

        private void releaseDetainedLicenseToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var LicenseID = dgvDetainedLicenses.CurrentRow.Cells["L.ID"].Value;

            frmReleaseDetainedLicenseApplication frm = new frmReleaseDetainedLicenseApplication();
            frm.LoadData((int)LicenseID);
            frm.Update += (sender, e) => { LoadData(); };
            frm.MdiParent = this.MdiParent;
            frm.Show();
        }

        private void showPersonLicenseHistoryToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var NationalNo = dgvDetainedLicenses.CurrentRow.Cells["N.No"].Value;
            FrmPersonInfo frm = new FrmPersonInfo(clsPerson.GetPersonByNatinalNo((string)NationalNo).ID);
            frm.MdiParent = this.MdiParent;
            frm.Show();

        }

        private void cmsApplications_Opening(object sender, CancelEventArgs e)
        {
            var isReleased = (bool)dgvDetainedLicenses.CurrentRow.Cells["is Released"].Value;
            if (isReleased)
            {
                releaseDetainedLicenseToolStripMenuItem.Enabled = false;
            }
            else
            {
                releaseDetainedLicenseToolStripMenuItem.Enabled = true;

            }
        }
    }
}
