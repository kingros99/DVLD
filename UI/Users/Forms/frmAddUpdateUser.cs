using BL;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Text.RegularExpressions;
using System.Windows.Forms;

namespace UI.Users.Forms
{
    public partial class frmAddUpdateUser : Form
    {
        enMode mode;

        clsPerson person;

        int personID;

        public event EventHandler Update;

        public void OnUpdate(object sender, EventArgs e)
        {
            Update?.Invoke(sender, e);
        }

        public frmAddUpdateUser()
        {
            mode = enMode.New;
            HandleFormType();
            InitializeComponent();

        }
        public frmAddUpdateUser(int personID)
        {
            mode = enMode.Update;
            HandleFormType(personID);
            InitializeComponent();

        }

        private void HandleFormType(int ID = -1)
        {
            switch (mode)
            {
                case enMode.New:
                    personID = ID;
                    lblTitle.Text = "Add New User";
                    break;
                case enMode.Update:
                    personID = ID;
                    lblTitle.Text = "Update User";
                    ctrlPersonCardWithFilter1.LoadPersonData(personID);
                    break;
            }
        }

        public bool CheckPasswordSimalirty()
        {
            return txtPassword.Text == txtConfirmPassword.Text;
        }

        public bool CheckPasswrodPattern()
        {
            return Regex.IsMatch(txtPassword.Text,clsUser.PasswordPattern);
        }

        private void HandleErrorProviderForPassword()
        {
            if (CheckPasswrodPattern() == false)
            {
                errorProvider1.SetError(txtPassword, "Password must be at least 8 characters long and contain at least one uppercase letter, one number, and one special character.\",\r\n\"Invalid Password");
                return;
            }
            else
            {
                errorProvider1.SetError(txtPassword, "");

            }

            if (!CheckPasswordSimalirty() && (txtPassword.Text!=""))
            {
                errorProvider1.SetError(txtConfirmPassword, "Passwords Doesn't Match");
            }
            else
            {
                errorProvider1.SetError(txtConfirmPassword, "Passwords Doesn't Match");
            }
        }
        private void btnPersonInfoNext_Click(object sender, EventArgs e)
        {

        }

        private void txtPassword_TextChanged(object sender, EventArgs e)
        {
            HandleErrorProviderForPassword();
        }

        private void txtConfirmPassword_TextChanged(object sender, EventArgs e)
        {
            HandleErrorProviderForPassword();
        }
    }
}
