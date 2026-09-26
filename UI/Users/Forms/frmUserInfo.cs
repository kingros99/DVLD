using BL;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace UI.Users.Forms
{
    public partial class frmUserInfo : Form
    {
        public event EventHandler Update;

        private void CtrlUserCard1_Update(object? sender, EventArgs e)
        {
            Update?.Invoke(this, EventArgs.Empty);
        }
        public frmUserInfo(int userID)
        {
            InitializeComponent();
            ctrlUserCard1.Update += CtrlUserCard1_Update;
            ctrlUserCard1.LoadUserData(userID);

        }
        // to work with main form without a database round
        // i need to check the updating to keep it optmized
        public frmUserInfo(clsUser user)
        {
            InitializeComponent();
            ctrlUserCard1.Update += CtrlUserCard1_Update;
            ctrlUserCard1.LoadUserData(user);

        }




    }
}
