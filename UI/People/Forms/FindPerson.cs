using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace UI.People.Forms
{
    public partial class FindPerson : Form
    {

        public event Action<int> PersonFond;

        private void OnPersonFound(int personId)
        {
            PersonFond?.Invoke(personId);
        }
        public FindPerson()
        {
            InitializeComponent();
        }

        private void btnCLose_Click(object sender, EventArgs e)
        {
            OnPersonFound(ctrlPersonCardWithFilter1.PersonID);
        }
    }
}
