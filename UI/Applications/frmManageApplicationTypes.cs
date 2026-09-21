using BL;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace UI.Applications
{
    public partial class frmManageApplicationTypes : Form
    {
        public DataTable ApplicationTypes;
        public frmManageApplicationTypes()
        {
            InitializeComponent();
        }

        public void OnUpdate(object sender, EventArgs e)
        {
            reloadData();
        }

        public void reloadData()
        {
            ApplicationTypes = clsApplicationType.GetAllApplicationTypes();
            dgvApplicationTypes.DataSource = ApplicationTypes;
            lblRecordsCount.Text = ApplicationTypes.Rows.Count.ToString();
        }

        private void frmManageApplicationTypes_Load(object sender, EventArgs e)
        {
            reloadData();
        }


        private void editToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int id = Convert.ToInt32(dgvApplicationTypes.SelectedRows[0].Cells["ID"].Value);
            frmEditApplicationType frm = new frmEditApplicationType(id);
            frm.MdiParent=this.MdiParent;
            frm.update+=OnUpdate;
            frm.Show();

        }


        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }


    }
}
