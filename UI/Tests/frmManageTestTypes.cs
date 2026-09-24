using BL;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using UI.Tests;

namespace UI.Tests
{
    public partial class frmManageTestTypes : Form
    {
        private DataTable TestTypes;

        public frmManageTestTypes()
        {
            InitializeComponent();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();

        }

        private void frmListTestTypes_Load(object sender, EventArgs e)
        {
            TestTypes = clsTestType.GetAllTestTypes();
            dgvTestTypes.DataSource = TestTypes;
            lblRecordsCount.Text = dgvTestTypes.Rows.Count.ToString();

            dgvTestTypes.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None;
            dgvTestTypes.AllowUserToResizeColumns = true;

            dgvTestTypes.Columns["ID"]!.Width = 70;
            dgvTestTypes.Columns["Title"]!.Width = 180;
            dgvTestTypes.Columns["Description"]!.Width = 350;

            dgvTestTypes.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.None;
            dgvTestTypes.RowTemplate.Height = 30;
        }

        private void editToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int currentSelectedID = (int)dgvTestTypes.CurrentRow.Cells[0].Value;
            frmEditTestType frm = new frmEditTestType(currentSelectedID);
            frm.update += frmListTestTypes_Load;
            frm.ShowDialog();

        }
    }
}
