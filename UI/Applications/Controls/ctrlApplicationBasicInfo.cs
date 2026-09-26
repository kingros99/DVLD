using BL;

namespace UI.Applications.Controls
{
    public partial class ctrlApplicationBasicInfo : UserControl
    {
        int ApplicationID;

        public EventHandler Update;

        public void OnUpdate(object sender, EventArgs e)
        {
            Update?.Invoke(this, e);
        }

        clsApplication application;
 

        public ctrlApplicationBasicInfo()
        {
            InitializeComponent();


        }

        public void LoadData(clsApplication application)
        {
            if (application == null)
            {
                llViewPersonInfo.Enabled = false;
                return;
            }
            this.application = application;
            this.ApplicationID = application.ApplicationID;

            FillData();
        }
      
        
        
        
        public void LoadData(int applicationID)
        {
            this.application = clsApplication.GetApplicationByID(applicationID);

            if (this.application == null) {
                llViewPersonInfo.Enabled = false;
                return;
            }
            this.ApplicationID = application.ApplicationID;
            FillData();
        }




        

        private void FillData()
        {
            lblApplicationID.Text = application.ApplicationID.ToString();
            lblDate.Text = application.ApplicationDate.ToShortDateString();
            lblStatus.Text = application.ApplicationStatus.ToString();
            lblFees.Text = application.PaidFees.ToString();
            lblCreatedByUser.Text = application.User.UserName;
            lblType.Text = clsGlobal.GetEnumDescription(application.ApplicationTypeID);
            lblStatusDate.Text = application.LastStatusDate.ToShortDateString();
            lblApplicant.Text = application.Person.FullName.ToString();
            llViewPersonInfo.Enabled = true;

        }

        private void llViewPersonInfo_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            Form parentForm = this.FindForm();
            // before this used to make a query to get the person and then another one inside to get the person again.. now it's better
            FrmPersonInfo frmPersonInfo =new FrmPersonInfo(application.Person);

            frmPersonInfo.Update += OnUpdate;
            frmPersonInfo.Show(parentForm);

        }
    }
}
