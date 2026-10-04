using BL;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using UI.Applications.International_License;
using UI.Properties;

namespace UI.Licenses
{
    public partial class ctrlDriverInternationalLicenseInfo : UserControl
    {
        private int _InternationalLicenseID;
        private clsInternationalLicense _InternationalLicense;
        private LinkLabel linkLabelFeesDetails;

        public ctrlDriverInternationalLicenseInfo()
        {
            InitializeComponent();
            AddFeesDetailsLink();
        }

        public int InternationalLicenseID
        {
            get { return _InternationalLicenseID; }
        }

        private void _LoadPersonImage()
        {
            if (_InternationalLicense.Driver.Person.Gender == "Male")
                pbPersonImage.Image = Resources.Male_512;
            else
                pbPersonImage.Image = Resources.Female_512;

            string ImagePath = _InternationalLicense.Driver.Person.ImagePath;

            if (ImagePath != "")
                if (File.Exists(ImagePath))
                    pbPersonImage.Load(ImagePath);
                else
                    MessageBox.Show("Could not find this image: = " + ImagePath, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);

        }

        public void LoadInfo(int InternationalLicenseID)
        {
            _InternationalLicenseID = InternationalLicenseID;
            _InternationalLicense = clsInternationalLicense.GetInternationalLicenseByID(_InternationalLicenseID);
            if (_InternationalLicense == null)
            {
                MessageBox.Show("Could not find Internationa License ID = " + _InternationalLicenseID.ToString(),
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                _InternationalLicenseID = -1;
                return;
            }

            lblInternationalLicenseID.Text = _InternationalLicense.InternationalLicenseID.ToString();
            lblApplicationID.Text = _InternationalLicense.ApplicationID.ToString();
            lblIsActive.Text = _InternationalLicense.IsActive ? "Yes" : "No";
            lblLocalLicenseID.Text = _InternationalLicense.IssuedUsingLocalLicenseID.ToString();
            lblFullName.Text = _InternationalLicense.Driver.Person.FullName;
            lblNationalNo.Text = _InternationalLicense.Driver.Person.NationalNo;
            lblGendor.Text = _InternationalLicense.Driver.Person.Gender ;
            lblDateOfBirth.Text = _InternationalLicense.Driver.Person.DateOfBirth.ToShortDateString();

            lblDriverID.Text = _InternationalLicense.DriverID.ToString();
            lblIssueDate.Text = _InternationalLicense.IssueDate.ToShortDateString();
            lblExpirationDate.Text =_InternationalLicense.ExpirationDate.ToShortDateString();
            linkLabelFeesDetails.Enabled = true;

            _LoadPersonImage();



        }

        public void LoadInfo(clsInternationalLicense internationalLicense)
        {
            if (internationalLicense == null)
            {
                MessageBox.Show(
                    "The international license information could not be loaded.",
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);

                _InternationalLicenseID = -1;
                return;
            }

            _InternationalLicense = internationalLicense;
            _InternationalLicenseID = internationalLicense.InternationalLicenseID;

            lblInternationalLicenseID.Text = _InternationalLicense.InternationalLicenseID.ToString();
            lblApplicationID.Text = _InternationalLicense.ApplicationID.ToString();
            lblIsActive.Text = _InternationalLicense.IsActive ? "Yes" : "No";
            lblLocalLicenseID.Text = _InternationalLicense.IssuedUsingLocalLicenseID.ToString();
            lblFullName.Text = _InternationalLicense.Driver.Person.FullName;
            lblNationalNo.Text = _InternationalLicense.Driver.Person.NationalNo;
            lblGendor.Text = _InternationalLicense.Driver.Person.Gender;
            lblDateOfBirth.Text = _InternationalLicense.Driver.Person.DateOfBirth.ToShortDateString();
            lblDriverID.Text = _InternationalLicense.DriverID.ToString();
            lblIssueDate.Text = _InternationalLicense.IssueDate.ToShortDateString();
            lblExpirationDate.Text = _InternationalLicense.ExpirationDate.ToShortDateString();
            linkLabelFeesDetails.Enabled = true;

            _LoadPersonImage();
        }

        private void AddFeesDetailsLink()
        {
            linkLabelFeesDetails = new LinkLabel();
            linkLabelFeesDetails.AutoSize = true;
            linkLabelFeesDetails.Enabled = false;
            linkLabelFeesDetails.Location = new Point(709, 225);
            linkLabelFeesDetails.Name = "linkLabelFeesDetails";
            linkLabelFeesDetails.Size = new Size(129, 25);
            linkLabelFeesDetails.TabIndex = 196;
            linkLabelFeesDetails.TabStop = true;
            linkLabelFeesDetails.Text = "Fees Details";
            linkLabelFeesDetails.LinkClicked += linkLabelFeesDetails_LinkClicked;

            groupBox1.Controls.Add(linkLabelFeesDetails);
        }

        private void OpenFeesDetails()
        {
            if (_InternationalLicense == null)
                return;

            frmInternationalLicensePaidFees frm =
                new frmInternationalLicensePaidFees(clsDriver.GetPersonIDByDriverID(_InternationalLicense.DriverID));

            Form parentForm = FindForm();
            frm.MdiParent = parentForm?.MdiParent;
            frm.Show();
        }

        private void linkLabelFeesDetails_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            OpenFeesDetails();
        }

    }
}
