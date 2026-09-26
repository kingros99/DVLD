using BL;
using System.Data;

namespace UI.Applications.Local_Driving_License
{
    public partial class frmManageLocalDrivingLicenseApplications : Form
    {
        DataTable dtLocalApplications;

        bool allowLetters = false;
        public frmManageLocalDrivingLicenseApplications()
        {
            InitializeComponent();
            Load();
        }

        public void Load()
        {
            dtLocalApplications = clsLocalDrivingLicenseApplications.GetAllLocalApplciations();
            lblRecordsCount.Text = dtLocalApplications.Rows.Count.ToString();
            dgvLocalDrivingLicenseApplications.DataSource = dtLocalApplications;
            dtLocalApplications.DefaultView.RowFilter = "";
            cbFilterBy.SelectedIndex = 0;

        }

        public void OnUpdate(object sender, EventArgs e)
        {
            Load();
        }


        private void FilterBySelectedColumn()
        {
            string selectedColumn = cbFilterBy.SelectedItem!.ToString()!;

            switch (selectedColumn)
            {
                // '=' matches the exact value, while 'LIKE' allows partial matching using patterns such as '%text%'.
                case "L.D.L.AppID":
                    var id = Int32.Parse(txtFilterValue.Text);
                    dtLocalApplications.DefaultView.RowFilter = $"[L. D. L. AppID] = {id}";
                    break;
                case "National No.":
                    dtLocalApplications.DefaultView.RowFilter = $"[National NO.] LIKE '{txtFilterValue.Text}%'";
                    break;

                case "Full Name":
                    dtLocalApplications.DefaultView.RowFilter = $"[Full Name] LIKE '{txtFilterValue.Text}%'";
                    break;

                case "Status":
                    dtLocalApplications.DefaultView.RowFilter = $"[Status] LIKE '{txtFilterValue.Text}%'";
                    break;

            }
            lblRecordsCount.Text = dtLocalApplications.Rows.Count.ToString();
        }


        public void AdjustSettingForSelectedSearchType()
        {
            string selectedValue = cbFilterBy.SelectedItem.ToString();
            txtFilterValue.Text = "";

            if (selectedValue == "None")
            {
                txtFilterValue.Visible = false;

            }
            else
            {
                txtFilterValue.Visible = true;
            }

            switch (selectedValue)
            {

                case "L.D.L.AppID":
                    allowLetters = false;
                    break;
                case "National No.":
                case "Full Name":
                case "Status":
                    allowLetters = true;
                    break;
            }
        }



        private void txtFilterValue_KeyPress(object sender, KeyPressEventArgs e)
        {
            bool isNumber = char.IsDigit(e.KeyChar);// block letters
            bool isControlKey = char.IsControl(e.KeyChar);

            if (!allowLetters && !isNumber && !isControlKey)
            {
                e.Handled = true;
            }
        }

        private void txtFilterValue_TextChanged(object sender, EventArgs e)
        {
            if (txtFilterValue.Text == "")
            {
                dtLocalApplications.DefaultView.RowFilter = "";
                lblRecordsCount.Text = dtLocalApplications.Rows.Count.ToString();
                return;
            }
            else
            {
                FilterBySelectedColumn();
            }
        }

        private void cbFilterBy_SelectedIndexChanged(object sender, EventArgs e)
        {
            AdjustSettingForSelectedSearchType();
            txtFilterValue.Focus();
        }

        private void showDetailsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int id = Convert.ToInt32(dgvLocalDrivingLicenseApplications!.CurrentRow!.Cells[0].Value);
            frmLocalDrivingLicenseApplicationInfo frm = new frmLocalDrivingLicenseApplicationInfo(id);
            frm.MdiParent = this.MdiParent;
            frm.Update += OnUpdate;
            frm.Show();

        }

        private void btnAddNewApplication_Click(object sender, EventArgs e)
        {
            frmAddUpdateLocalDrivingLicesnseApplication frm = new frmAddUpdateLocalDrivingLicesnseApplication();
            frm.Update += OnUpdate;
            frm.MdiParent = this.MdiParent;
            frm.Show();
        }
    }
}
