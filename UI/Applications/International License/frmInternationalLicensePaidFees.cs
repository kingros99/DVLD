namespace UI.Applications.International_License
{
    public partial class frmInternationalLicensePaidFees : Form
    {
        public frmInternationalLicensePaidFees(int personID)
        {
            InitializeComponent();
            ctrlInternationalLicensePaidFees1.LoadData(personID);
        }

        private void frmInternationalLicensePaidFees_Load(object sender, EventArgs e)
        {

        }
    }
}
