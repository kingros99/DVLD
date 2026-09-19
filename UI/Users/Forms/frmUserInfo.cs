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



       
    }
}
