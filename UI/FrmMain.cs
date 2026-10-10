using UI.Applications;
using UI.Applications.International_License;
using UI.Applications.Local_Driving_License;
using UI.Applications.Release_Detained_License;
using UI.Applications.Renew_License;
using UI.Applications.Replace_or_Renew_old_License;
using UI.Drivers;
using UI.Licenses;
using UI.Tests;
using UI.Users.Forms;

namespace UI
{
    public partial class FrmMain : Form
    {

        public event EventHandler SignOut;

        public void OnSignOut()
        {
            SignOut?.Invoke(this, EventArgs.Empty);
        }
        public FrmMain()
        {
            InitializeComponent();
        }

        private void peopleToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FrmManagePeople frmManagePeople = new FrmManagePeople();
            frmManagePeople.MdiParent = this;
            frmManagePeople.Show();
        }

        private void usersToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmManageUsers frmManageUsers = new frmManageUsers();
            frmManageUsers.MdiParent = this;
            frmManageUsers.Show();
        }

        private void signOutToolStripMenuItem_Click(object sender, EventArgs e)
        {
            OnSignOut();
        }



        private void FrmMain_FormClosing_1(object sender, FormClosingEventArgs e)
        {
            Application.Exit();
        }

        private void currentUserInfoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmUserInfo frmUserInfo = new frmUserInfo(clsGlobal.CurrentUser);
            frmUserInfo.MdiParent = this;
            frmUserInfo.Show();
        }

        private void changePasswordToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmChangePassword frmChangePassword = new frmChangePassword(clsGlobal.CurrentUser);
            frmChangePassword.MdiParent = this;
            frmChangePassword.Show();
        }

        private void manageTestTypesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmManageTestTypes frmManageTestTypes = new frmManageTestTypes();
            frmManageTestTypes.MdiParent = this;
            frmManageTestTypes.Show();
        }

        private void manageApplicationTypesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmManageApplicationTypes frmManageApplicationTypes = new frmManageApplicationTypes();
            frmManageApplicationTypes.MdiParent = this;
            frmManageApplicationTypes.Show();
        }

        private void localDrivingLicenseApplicationsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmManageLocalDrivingLicenseApplications frmManageLocalDrivingLicenseApplications = new frmManageLocalDrivingLicenseApplications();
            frmManageLocalDrivingLicenseApplications.MdiParent = this;
            frmManageLocalDrivingLicenseApplications.Show();
        }

        private void localLicenseToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmAddUpdateLocalDrivingLicesnseApplication frmAddUpdateLocalDrivingLicesnseApplication = new frmAddUpdateLocalDrivingLicesnseApplication();
            frmAddUpdateLocalDrivingLicesnseApplication.MdiParent = this;
            frmAddUpdateLocalDrivingLicesnseApplication.Show();
        }

        private void driversToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmListDrivers frmListDrivers = new frmListDrivers();
            frmListDrivers.MdiParent = this;
            frmListDrivers.Show();
        }

        private void internationalLicenseToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmNewInternationalLicenseApplication frm = new frmNewInternationalLicenseApplication();
            frm.MdiParent = this;
            frm.Show();
        }

        private void internationalLicenseApplicationsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmManageInternationalLicesnseApplications frm = new frmManageInternationalLicesnseApplications();
            frm.MdiParent = this;
            frm.Show();
        }

        private void renewDrivingLicenseToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmRenewLocalDrivingLicenseApplication frm = new frmRenewLocalDrivingLicenseApplication();
            frm.MdiParent = this;
            frm.Show();
        }

        private void replacementForLostOrDamagedLicenseToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmReplaceLostOrDamagedLicenseApplication frm = new frmReplaceLostOrDamagedLicenseApplication();
            frm.MdiParent = this;
            frm.Show();
        }

        private void detainLicenseToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            frmDetainLicenseApplication frm = new frmDetainLicenseApplication();
            frm.MdiParent = this;
            frm.Show();
        }

        private void manageDetainedLicensesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmManageDetainedLicenses frm = new frmManageDetainedLicenses();
            frm.MdiParent = this;
            frm.Show();
        }

        private void releaseDetainedLicenseToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmReleaseDetainedLicenseApplication frm = new frmReleaseDetainedLicenseApplication();
            frm.MdiParent = this;
            frm.Show();
        }

        
    }
}
