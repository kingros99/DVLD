using BL;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace UI
{
    public partial class FrmPersonInfo : Form
    {
        public event EventHandler Update;

        private void CtrlPersonCard1_Update(object? sender, EventArgs e)
        {
            Update?.Invoke(this, EventArgs.Empty);
        }

        public FrmPersonInfo(int personId)
        {
            InitializeComponent();

            ctrlPersonCard1.Update += CtrlPersonCard1_Update;

            ctrlPersonCard1.LoadPersonInfo(personId);
        }
        public FrmPersonInfo(clsPerson person)
        {
            InitializeComponent();

            ctrlPersonCard1.Update += CtrlPersonCard1_Update;

            ctrlPersonCard1.LoadPersonInfo(person);
        }
    }
    }

