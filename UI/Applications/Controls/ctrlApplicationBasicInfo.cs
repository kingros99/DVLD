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
        //public ctrlApplicationBasicInfo(int ApplicationID)
        //    : this(clsApplication.GetApplicationByID(ApplicationID))
        //{
        //    //very clever move to avoid making the same logic twice 
        //    //we delegate the first constructor to the socend one
        //}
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
            lblCreatedByUser.Text = clsUser.GetUserNameByUserID(application.CreatedByUserID);
            lblType.Text = clsGlobal.GetEnumDescription(application.ApplicationTypeID);
            lblStatusDate.Text = application.LastStatusDate.ToShortDateString();
            lblApplicant.Text = application.ApplicantPersonID.ToString();
            llViewPersonInfo.Enabled = true;

        }

        private void llViewPersonInfo_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            Form parentForm = this.FindForm();

            FrmPersonInfo frmPersonInfo =new FrmPersonInfo(application.ApplicantPersonID);

            frmPersonInfo.Update += OnUpdate;
            frmPersonInfo.Show(parentForm);

        }
    }
}
