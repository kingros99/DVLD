using BL;
using System;
using System.Windows.Forms;
// using BusinessLogicLayer; // Uncomment and replace with your actual BLL namespace

namespace UI.Applications.International_License
{
    public partial class ctrlInternationalLicensePaidFees : UserControl
    {
        private int _PersonID = -1;
        private decimal _PaidFees = 0m;

        public int PersonID
        {
            get { return _PersonID; }
        }

        public decimal PaidFees
        {
            get { return _PaidFees; }
        }

        public ctrlInternationalLicensePaidFees()
        {
            InitializeComponent();
        }

        public void LoadData(int personID)
        {
            if (personID <= 0)
            {
                ResetDefaultValues();
                return;
            }

            _PersonID = personID;

            // Replace 'clsInternationalLicense' with the class name where your static method lives
            _PaidFees = clsInternationalLicense.GetInternationalLicensePaidFeesByPersonID(_PersonID);

            lblPaidFeesValue.Text = _PaidFees.ToString("0.00");
        }

        public void ResetDefaultValues()
        {
            _PersonID = -1;
            _PaidFees = 0m;

            lblPaidFeesValue.ForeColor = Color.FromArgb(220, 38, 38); // Modern Crimson Red (or use Color.Red)
            lblPaidFeesValue.Font = new Font("Segoe UI", 14F, FontStyle.Bold); // Scaled down so the text fits
            lblPaidFeesValue.Text = "No International License For This Person";
        }
    }
}