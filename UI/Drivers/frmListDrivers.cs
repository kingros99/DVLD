
using BL;
using System;
using System.Data;
using System.Security.Policy;
using System.Windows.Forms;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace UI.Drivers
{
    public partial class frmListDrivers : Form
    {
        public DataTable dtDrivers = clsDriver.GetAllDrivers();

        bool allowLetters = false;

        public frmListDrivers()
        {
            InitializeComponent();
        }

        private void frmListDrivers_Load(object sender, EventArgs e)
        {
            LoadData();
        }

        private void LoadData()
        {
            LoadDriversData();
            cbFilterBy.SelectedIndex = 0;

        }

        private void LoadDriversData()
        {
            dtDrivers = clsDriver.GetAllDrivers();

            dgvDrivers.DataSource = dtDrivers;

            dtDrivers.DefaultView.RowFilter = "";

            lblRecordsCount.Text = dtDrivers.DefaultView.Count.ToString();

        }

        private void cbFilterBy_SelectedIndexChanged(object sender, EventArgs e)
        {
            ShowOrHideAndAdjustSettings();
        }

        private void txtFilterValue_TextChanged(object sender, EventArgs e)
        {
            if (txtFilterValue.Text.Length == 0)
            {
                dtDrivers.DefaultView.RowFilter = "";
                lblRecordsCount.Text = dtDrivers.DefaultView.Count.ToString();
                return;
            }

            FilterBySelectedColumn();
        }

        private void FilterBySelectedColumn()
        {
            string selectedColumn = cbFilterBy.SelectedItem!.ToString()!;

            switch (selectedColumn)
            {
                case "Driver ID":
                    dtDrivers.DefaultView.RowFilter =
                        $"[Driver ID] = {txtFilterValue.Text}";
                    break;

                case "Person ID":
                    dtDrivers.DefaultView.RowFilter =
                        $"[Person ID] = {txtFilterValue.Text}";
                    break;

                case "National No.":
                    dtDrivers.DefaultView.RowFilter =
                        $"[National No.] LIKE '{txtFilterValue.Text}%'";
                    break;

                case "Full Name":
                    dtDrivers.DefaultView.RowFilter =
                        $"[Full Name] LIKE '{txtFilterValue.Text}%'";
                    break;

                case "Date":
                    dtDrivers.DefaultView.RowFilter =
                        $"[Date] LIKE '{txtFilterValue.Text}%'";
                    break;

                case "Active Licenses":
                    dtDrivers.DefaultView.RowFilter =
                        $"[Active Licenses] = {txtFilterValue.Text}";
                    break;
            }
            lblRecordsCount.Text = dtDrivers.DefaultView.Count.ToString();

        }

        private void ShowOrHideAndAdjustSettings()
        {
            string selectedColumn = cbFilterBy.SelectedItem!.ToString()!;

            if (selectedColumn == "None")
            {
                txtFilterValue.Visible = false;
                dgvDrivers.DataSource = dtDrivers;
                dtDrivers.DefaultView.RowFilter = "";
                return;
            }

            txtFilterValue.Visible = true;

            switch (selectedColumn)
            {
                case "Driver ID":
                case "Person ID":
                case "Date":
                case "Active Licenses":
                    allowLetters = false;
                    break;

                case "National No.":
                case "Full Name":
                    allowLetters = true;
                    break;
            }
        }

        private void txtFilterValue_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!allowLetters && char.IsLetter(e.KeyChar))
            {
                e.Handled = true;

                errorProviderForFilter.SetError(
                    txtFilterValue,
                    "Only Nums Are Allowed.");

                return;
            }

            errorProviderForFilter.SetError(txtFilterValue, "");
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}

