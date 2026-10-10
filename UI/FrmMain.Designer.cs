namespace UI
{
    partial class FrmMain
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmMain));
            menuStrip1 = new MenuStrip();
            applicationsToolStripMenuItem = new ToolStripMenuItem();
            drivingLicensesServicesToolStripMenuItem = new ToolStripMenuItem();
            newDrivingLicenseToolStripMenuItem = new ToolStripMenuItem();
            localLicenseToolStripMenuItem = new ToolStripMenuItem();
            internationalLicenseToolStripMenuItem = new ToolStripMenuItem();
            renewDrivingLicenseToolStripMenuItem = new ToolStripMenuItem();
            replacementForLostOrDamagedLicenseToolStripMenuItem = new ToolStripMenuItem();
            releasDetainedDrivingLicenseToolStripMenuItem = new ToolStripMenuItem();
            retakeTestToolStripMenuItem = new ToolStripMenuItem();
            manageApplicationsToolStripMenuItem = new ToolStripMenuItem();
            localDrivingLicenseApplicationsToolStripMenuItem = new ToolStripMenuItem();
            internationalLicenseApplicationsToolStripMenuItem = new ToolStripMenuItem();
            detainLicenseToolStripMenuItem = new ToolStripMenuItem();
            manageDetainedLicensesToolStripMenuItem = new ToolStripMenuItem();
            detainLicenseToolStripMenuItem1 = new ToolStripMenuItem();
            releaseDetainedLicenseToolStripMenuItem = new ToolStripMenuItem();
            manageApplicationTypesToolStripMenuItem = new ToolStripMenuItem();
            manageTestTypesToolStripMenuItem = new ToolStripMenuItem();
            peopleToolStripMenuItem = new ToolStripMenuItem();
            driversToolStripMenuItem = new ToolStripMenuItem();
            usersToolStripMenuItem = new ToolStripMenuItem();
            accountSettingsToolStripMenuItem = new ToolStripMenuItem();
            currentUserInfoToolStripMenuItem = new ToolStripMenuItem();
            changePasswordToolStripMenuItem = new ToolStripMenuItem();
            signOutToolStripMenuItem = new ToolStripMenuItem();
            imageList1 = new ImageList(components);
            menuStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // menuStrip1
            // 
            menuStrip1.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            menuStrip1.ImageScalingSize = new Size(64, 64);
            menuStrip1.Items.AddRange(new ToolStripItem[] { applicationsToolStripMenuItem, peopleToolStripMenuItem, driversToolStripMenuItem, usersToolStripMenuItem, accountSettingsToolStripMenuItem });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(2172, 72);
            menuStrip1.TabIndex = 0;
            menuStrip1.Text = "menuStrip1";
            // 
            // applicationsToolStripMenuItem
            // 
            applicationsToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { drivingLicensesServicesToolStripMenuItem, manageApplicationsToolStripMenuItem, detainLicenseToolStripMenuItem, manageApplicationTypesToolStripMenuItem, manageTestTypesToolStripMenuItem });
            applicationsToolStripMenuItem.Image = Properties.Resources.Applications_64;
            applicationsToolStripMenuItem.Name = "applicationsToolStripMenuItem";
            applicationsToolStripMenuItem.Size = new Size(188, 68);
            applicationsToolStripMenuItem.Text = "Applications";
            // 
            // drivingLicensesServicesToolStripMenuItem
            // 
            drivingLicensesServicesToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { newDrivingLicenseToolStripMenuItem, renewDrivingLicenseToolStripMenuItem, replacementForLostOrDamagedLicenseToolStripMenuItem, releasDetainedDrivingLicenseToolStripMenuItem, retakeTestToolStripMenuItem });
            drivingLicensesServicesToolStripMenuItem.Image = Properties.Resources.Driver_License_48;
            drivingLicensesServicesToolStripMenuItem.Name = "drivingLicensesServicesToolStripMenuItem";
            drivingLicensesServicesToolStripMenuItem.Size = new Size(350, 70);
            drivingLicensesServicesToolStripMenuItem.Text = "Driving Licenses Services";
            // 
            // newDrivingLicenseToolStripMenuItem
            // 
            newDrivingLicenseToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { localLicenseToolStripMenuItem, internationalLicenseToolStripMenuItem });
            newDrivingLicenseToolStripMenuItem.Image = Properties.Resources.New_Driving_License_321;
            newDrivingLicenseToolStripMenuItem.Name = "newDrivingLicenseToolStripMenuItem";
            newDrivingLicenseToolStripMenuItem.Size = new Size(476, 70);
            newDrivingLicenseToolStripMenuItem.Text = "New Driving License";
            // 
            // localLicenseToolStripMenuItem
            // 
            localLicenseToolStripMenuItem.Image = Properties.Resources.Local_321;
            localLicenseToolStripMenuItem.Name = "localLicenseToolStripMenuItem";
            localLicenseToolStripMenuItem.Size = new Size(303, 70);
            localLicenseToolStripMenuItem.Text = "Local License";
            localLicenseToolStripMenuItem.Click += localLicenseToolStripMenuItem_Click;
            // 
            // internationalLicenseToolStripMenuItem
            // 
            internationalLicenseToolStripMenuItem.Image = Properties.Resources.International_32;
            internationalLicenseToolStripMenuItem.Name = "internationalLicenseToolStripMenuItem";
            internationalLicenseToolStripMenuItem.Size = new Size(303, 70);
            internationalLicenseToolStripMenuItem.Text = "International License";
            internationalLicenseToolStripMenuItem.Click += internationalLicenseToolStripMenuItem_Click;
            // 
            // renewDrivingLicenseToolStripMenuItem
            // 
            renewDrivingLicenseToolStripMenuItem.Image = Properties.Resources.Renew_Driving_License_32;
            renewDrivingLicenseToolStripMenuItem.Name = "renewDrivingLicenseToolStripMenuItem";
            renewDrivingLicenseToolStripMenuItem.Size = new Size(476, 70);
            renewDrivingLicenseToolStripMenuItem.Text = "Renew Driving License";
            renewDrivingLicenseToolStripMenuItem.Click += renewDrivingLicenseToolStripMenuItem_Click;
            // 
            // replacementForLostOrDamagedLicenseToolStripMenuItem
            // 
            replacementForLostOrDamagedLicenseToolStripMenuItem.Image = Properties.Resources.Damaged_Driving_License_32;
            replacementForLostOrDamagedLicenseToolStripMenuItem.Name = "replacementForLostOrDamagedLicenseToolStripMenuItem";
            replacementForLostOrDamagedLicenseToolStripMenuItem.Size = new Size(476, 70);
            replacementForLostOrDamagedLicenseToolStripMenuItem.Text = "Replacement for Lost or Damaged License";
            replacementForLostOrDamagedLicenseToolStripMenuItem.Click += replacementForLostOrDamagedLicenseToolStripMenuItem_Click;
            // 
            // releasDetainedDrivingLicenseToolStripMenuItem
            // 
            releasDetainedDrivingLicenseToolStripMenuItem.Image = Properties.Resources.Detained_Driving_License_32;
            releasDetainedDrivingLicenseToolStripMenuItem.Name = "releasDetainedDrivingLicenseToolStripMenuItem";
            releasDetainedDrivingLicenseToolStripMenuItem.Size = new Size(476, 70);
            releasDetainedDrivingLicenseToolStripMenuItem.Text = "Release Detained Driving License";
            // 
            // retakeTestToolStripMenuItem
            // 
            retakeTestToolStripMenuItem.Image = Properties.Resources.Retake_Test_32;
            retakeTestToolStripMenuItem.Name = "retakeTestToolStripMenuItem";
            retakeTestToolStripMenuItem.Size = new Size(476, 70);
            retakeTestToolStripMenuItem.Text = "Retake Test";
            // 
            // manageApplicationsToolStripMenuItem
            // 
            manageApplicationsToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { localDrivingLicenseApplicationsToolStripMenuItem, internationalLicenseApplicationsToolStripMenuItem });
            manageApplicationsToolStripMenuItem.Image = Properties.Resources.Applications;
            manageApplicationsToolStripMenuItem.Name = "manageApplicationsToolStripMenuItem";
            manageApplicationsToolStripMenuItem.Size = new Size(350, 70);
            manageApplicationsToolStripMenuItem.Text = "Manage Applications";
            // 
            // localDrivingLicenseApplicationsToolStripMenuItem
            // 
            localDrivingLicenseApplicationsToolStripMenuItem.Image = Properties.Resources.LocalDriving_License1;
            localDrivingLicenseApplicationsToolStripMenuItem.Name = "localDrivingLicenseApplicationsToolStripMenuItem";
            localDrivingLicenseApplicationsToolStripMenuItem.Size = new Size(411, 70);
            localDrivingLicenseApplicationsToolStripMenuItem.Text = "Local Driving License Applications";
            localDrivingLicenseApplicationsToolStripMenuItem.Click += localDrivingLicenseApplicationsToolStripMenuItem_Click;
            // 
            // internationalLicenseApplicationsToolStripMenuItem
            // 
            internationalLicenseApplicationsToolStripMenuItem.Image = Properties.Resources.International_321;
            internationalLicenseApplicationsToolStripMenuItem.Name = "internationalLicenseApplicationsToolStripMenuItem";
            internationalLicenseApplicationsToolStripMenuItem.Size = new Size(411, 70);
            internationalLicenseApplicationsToolStripMenuItem.Text = "International License Applications";
            internationalLicenseApplicationsToolStripMenuItem.Click += internationalLicenseApplicationsToolStripMenuItem_Click;
            // 
            // detainLicenseToolStripMenuItem
            // 
            detainLicenseToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { manageDetainedLicensesToolStripMenuItem, detainLicenseToolStripMenuItem1, releaseDetainedLicenseToolStripMenuItem });
            detainLicenseToolStripMenuItem.Image = Properties.Resources.Detain_64;
            detainLicenseToolStripMenuItem.Name = "detainLicenseToolStripMenuItem";
            detainLicenseToolStripMenuItem.Size = new Size(350, 70);
            detainLicenseToolStripMenuItem.Text = "Detain Licenses";
            // 
            // manageDetainedLicensesToolStripMenuItem
            // 
            manageDetainedLicensesToolStripMenuItem.Image = Properties.Resources.Detain_642;
            manageDetainedLicensesToolStripMenuItem.Name = "manageDetainedLicensesToolStripMenuItem";
            manageDetainedLicensesToolStripMenuItem.Size = new Size(349, 70);
            manageDetainedLicensesToolStripMenuItem.Text = "Manage Detained Licenses";
            manageDetainedLicensesToolStripMenuItem.Click += manageDetainedLicensesToolStripMenuItem_Click;
            // 
            // detainLicenseToolStripMenuItem1
            // 
            detainLicenseToolStripMenuItem1.Image = Properties.Resources.Detain_641;
            detainLicenseToolStripMenuItem1.Name = "detainLicenseToolStripMenuItem1";
            detainLicenseToolStripMenuItem1.Size = new Size(349, 70);
            detainLicenseToolStripMenuItem1.Text = "Detain License";
            detainLicenseToolStripMenuItem1.Click += detainLicenseToolStripMenuItem1_Click;
            // 
            // releaseDetainedLicenseToolStripMenuItem
            // 
            releaseDetainedLicenseToolStripMenuItem.Image = Properties.Resources.Release_Detained_License_64;
            releaseDetainedLicenseToolStripMenuItem.Name = "releaseDetainedLicenseToolStripMenuItem";
            releaseDetainedLicenseToolStripMenuItem.Size = new Size(349, 70);
            releaseDetainedLicenseToolStripMenuItem.Text = "Release Detained License";
            releaseDetainedLicenseToolStripMenuItem.Click += releaseDetainedLicenseToolStripMenuItem_Click;
            // 
            // manageApplicationTypesToolStripMenuItem
            // 
            manageApplicationTypesToolStripMenuItem.Image = Properties.Resources.Application_Types_64;
            manageApplicationTypesToolStripMenuItem.Name = "manageApplicationTypesToolStripMenuItem";
            manageApplicationTypesToolStripMenuItem.Size = new Size(350, 70);
            manageApplicationTypesToolStripMenuItem.Text = "Manage Application Types";
            manageApplicationTypesToolStripMenuItem.Click += manageApplicationTypesToolStripMenuItem_Click;
            // 
            // manageTestTypesToolStripMenuItem
            // 
            manageTestTypesToolStripMenuItem.Image = Properties.Resources.Test_Type_64;
            manageTestTypesToolStripMenuItem.Name = "manageTestTypesToolStripMenuItem";
            manageTestTypesToolStripMenuItem.Size = new Size(350, 70);
            manageTestTypesToolStripMenuItem.Text = "Manage Test Types";
            manageTestTypesToolStripMenuItem.Click += manageTestTypesToolStripMenuItem_Click;
            // 
            // peopleToolStripMenuItem
            // 
            peopleToolStripMenuItem.Image = Properties.Resources.People_64;
            peopleToolStripMenuItem.Name = "peopleToolStripMenuItem";
            peopleToolStripMenuItem.Size = new Size(141, 68);
            peopleToolStripMenuItem.Text = "People";
            peopleToolStripMenuItem.Click += peopleToolStripMenuItem_Click;
            // 
            // driversToolStripMenuItem
            // 
            driversToolStripMenuItem.Image = Properties.Resources.Drivers_64;
            driversToolStripMenuItem.Name = "driversToolStripMenuItem";
            driversToolStripMenuItem.Size = new Size(145, 68);
            driversToolStripMenuItem.Text = "Drivers";
            driversToolStripMenuItem.Click += driversToolStripMenuItem_Click;
            // 
            // usersToolStripMenuItem
            // 
            usersToolStripMenuItem.Image = Properties.Resources.Users_2_64;
            usersToolStripMenuItem.Name = "usersToolStripMenuItem";
            usersToolStripMenuItem.Size = new Size(130, 68);
            usersToolStripMenuItem.Text = "Users";
            usersToolStripMenuItem.Click += usersToolStripMenuItem_Click;
            // 
            // accountSettingsToolStripMenuItem
            // 
            accountSettingsToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { currentUserInfoToolStripMenuItem, changePasswordToolStripMenuItem, signOutToolStripMenuItem });
            accountSettingsToolStripMenuItem.Image = Properties.Resources.account_settings_64;
            accountSettingsToolStripMenuItem.Name = "accountSettingsToolStripMenuItem";
            accountSettingsToolStripMenuItem.Size = new Size(224, 68);
            accountSettingsToolStripMenuItem.Text = "Account Settings";
            // 
            // currentUserInfoToolStripMenuItem
            // 
            currentUserInfoToolStripMenuItem.Image = Properties.Resources.PersonDetails_322;
            currentUserInfoToolStripMenuItem.Name = "currentUserInfoToolStripMenuItem";
            currentUserInfoToolStripMenuItem.Size = new Size(278, 70);
            currentUserInfoToolStripMenuItem.Text = "Current User Info";
            currentUserInfoToolStripMenuItem.Click += currentUserInfoToolStripMenuItem_Click;
            // 
            // changePasswordToolStripMenuItem
            // 
            changePasswordToolStripMenuItem.Image = Properties.Resources.Password_32;
            changePasswordToolStripMenuItem.Name = "changePasswordToolStripMenuItem";
            changePasswordToolStripMenuItem.Size = new Size(278, 70);
            changePasswordToolStripMenuItem.Text = "Change Password";
            changePasswordToolStripMenuItem.Click += changePasswordToolStripMenuItem_Click;
            // 
            // signOutToolStripMenuItem
            // 
            signOutToolStripMenuItem.Image = Properties.Resources.sign_out_32__2;
            signOutToolStripMenuItem.Name = "signOutToolStripMenuItem";
            signOutToolStripMenuItem.Size = new Size(278, 70);
            signOutToolStripMenuItem.Text = "Sign Out";
            signOutToolStripMenuItem.Click += signOutToolStripMenuItem_Click;
            // 
            // imageList1
            // 
            imageList1.ColorDepth = ColorDepth.Depth32Bit;
            imageList1.ImageStream = (ImageListStreamer)resources.GetObject("imageList1.ImageStream");
            imageList1.TransparentColor = Color.Transparent;
            imageList1.Images.SetKeyName(0, "account_settings 64.png");
            imageList1.Images.SetKeyName(1, "Add New User 32.png");
            imageList1.Images.SetKeyName(2, "Add New User 72.png");
            imageList1.Images.SetKeyName(3, "Add Person 40.png");
            imageList1.Images.SetKeyName(4, "Add Person 72.png");
            imageList1.Images.SetKeyName(5, "AddAppointment 32.png");
            imageList1.Images.SetKeyName(6, "AddPerson 32.png");
            imageList1.Images.SetKeyName(7, "Address 32.png");
            imageList1.Images.SetKeyName(8, "Application Types 64.png");
            imageList1.Images.SetKeyName(9, "Application Types 512.png");
            imageList1.Images.SetKeyName(10, "Applications 64.png");
            imageList1.Images.SetKeyName(11, "Applications.png");
            imageList1.Images.SetKeyName(12, "ApplicationTitle.png");
            imageList1.Images.SetKeyName(13, "ApplicationType.png");
            imageList1.Images.SetKeyName(14, "Calendar 32.png");
            imageList1.Images.SetKeyName(15, "call 32.png");
            imageList1.Images.SetKeyName(16, "Cars 48.png");
            imageList1.Images.SetKeyName(17, "Close 32.png");
            imageList1.Images.SetKeyName(18, "Close 64.png");
            imageList1.Images.SetKeyName(19, "CloseBlack.png");
            imageList1.Images.SetKeyName(20, "closeBlack32.png");
            imageList1.Images.SetKeyName(21, "Count 32.png");
            imageList1.Images.SetKeyName(22, "Country 32.png");
            imageList1.Images.SetKeyName(23, "cross 32.png");
            imageList1.Images.SetKeyName(24, "cross 64.png");
            imageList1.Images.SetKeyName(25, "Damaged Driving License 32.png");
            imageList1.Images.SetKeyName(26, "Delete 32 2.png");
            imageList1.Images.SetKeyName(27, "Delete 32.png");
            imageList1.Images.SetKeyName(28, "Delete User 32.png");
            imageList1.Images.SetKeyName(29, "Detain 32.png");
            imageList1.Images.SetKeyName(30, "Detain 64.png");
            imageList1.Images.SetKeyName(31, "Detain 512.png");
            imageList1.Images.SetKeyName(32, "Detained Driving License 32.png");
            imageList1.Images.SetKeyName(33, "Driver License 48.png");
            imageList1.Images.SetKeyName(34, "Driver Main.png");
            imageList1.Images.SetKeyName(35, "Drivers 64.png");
            imageList1.Images.SetKeyName(36, "driving-test 512.png");
            imageList1.Images.SetKeyName(37, "DVLD Logo.png");
            imageList1.Images.SetKeyName(38, "edit 32.png");
            imageList1.Images.SetKeyName(39, "Edit User 32.png");
            imageList1.Images.SetKeyName(40, "Email 32.png");
            imageList1.Images.SetKeyName(41, "Exit 64.png");
            imageList1.Images.SetKeyName(42, "Faild.png");
            imageList1.Images.SetKeyName(43, "Female 512.png");
            imageList1.Images.SetKeyName(44, "IconLogo.png");
            imageList1.Images.SetKeyName(45, "International 32.png");
            imageList1.Images.SetKeyName(46, "IssueDrivingLicense 32.png");
            imageList1.Images.SetKeyName(47, "License Type 32.png");
            imageList1.Images.SetKeyName(48, "License View 32.png");
            imageList1.Images.SetKeyName(49, "LicenseView 400.png");
            imageList1.Images.SetKeyName(50, "List 32.png");
            imageList1.Images.SetKeyName(51, "Local 32.png");
            imageList1.Images.SetKeyName(52, "Local Driving License 512.png");
            imageList1.Images.SetKeyName(53, "LocalDriving License.png");
            imageList1.Images.SetKeyName(54, "Logo Final.jpg");
            imageList1.Images.SetKeyName(55, "Lost Driving License 32.png");
            imageList1.Images.SetKeyName(56, "Male 512.png");
            imageList1.Images.SetKeyName(57, "Man 32.png");
            imageList1.Images.SetKeyName(58, "Manage Applications 32.png");
            imageList1.Images.SetKeyName(59, "Manage Applications 64.png");
            imageList1.Images.SetKeyName(60, "Manage People.png");
            imageList1.Images.SetKeyName(61, "money 32 - 2.png");
            imageList1.Images.SetKeyName(62, "money 32.png");
            imageList1.Images.SetKeyName(63, "New Application 64.png");
            imageList1.Images.SetKeyName(64, "New Driving License 32.png");
            imageList1.Images.SetKeyName(65, "Next 32.png");
            imageList1.Images.SetKeyName(66, "Next 64.png");
            imageList1.Images.SetKeyName(67, "Notes 32.png");
            imageList1.Images.SetKeyName(68, "Number 32.png");
            imageList1.Images.SetKeyName(69, "Passed.png");
            imageList1.Images.SetKeyName(70, "PassedTests 32.png");
            imageList1.Images.SetKeyName(71, "Password 32.png");
            imageList1.Images.SetKeyName(72, "People 64.png");
            imageList1.Images.SetKeyName(73, "People 400.png");
            imageList1.Images.SetKeyName(74, "People 512.png");
            imageList1.Images.SetKeyName(75, "Person 32.png");
            imageList1.Images.SetKeyName(76, "PersonDetails 32.png");
            imageList1.Images.SetKeyName(77, "PersonLicenseHistory 32.png");
            imageList1.Images.SetKeyName(78, "PersonLicenseHistory 512.png");
            imageList1.Images.SetKeyName(79, "Phone 32.png");
            imageList1.Images.SetKeyName(80, "Prev 32.png");
            imageList1.Images.SetKeyName(81, "Prev 64.png");
            imageList1.Images.SetKeyName(82, "Question 32.png");
            imageList1.Images.SetKeyName(83, "Release Detained License 32.png");
            imageList1.Images.SetKeyName(84, "Release Detained License 64.png");
            imageList1.Images.SetKeyName(85, "Release Detained License 512.png");
            imageList1.Images.SetKeyName(86, "Renew Driving License 32.png");
            imageList1.Images.SetKeyName(87, "Retake Test 32.png");
            imageList1.Images.SetKeyName(88, "Save 32.png");
            imageList1.Images.SetKeyName(89, "Schedule Test 32.png");
            imageList1.Images.SetKeyName(90, "Schedule Test 512.png");
            imageList1.Images.SetKeyName(91, "SearchPerson.png");
            imageList1.Images.SetKeyName(92, "send email 32.png");
            imageList1.Images.SetKeyName(93, "Sign Out 32.png");
            imageList1.Images.SetKeyName(94, "sign_in 32.png");
            imageList1.Images.SetKeyName(95, "sign_out 32 -2.png");
            imageList1.Images.SetKeyName(96, "SignOut 64.png");
            imageList1.Images.SetKeyName(97, "Street Test 32.png");
            imageList1.Images.SetKeyName(98, "Test 32.png");
            imageList1.Images.SetKeyName(99, "Test Type 64.png");
            imageList1.Images.SetKeyName(100, "TestType 32.png");
            imageList1.Images.SetKeyName(101, "TestType 512.png");
            imageList1.Images.SetKeyName(102, "User 32 -2.png");
            imageList1.Images.SetKeyName(103, "Users 2 64.png");
            imageList1.Images.SetKeyName(104, "Users 2 400.png");
            imageList1.Images.SetKeyName(105, "users 64.png");
            imageList1.Images.SetKeyName(106, "Vision 512.png");
            imageList1.Images.SetKeyName(107, "Vision Test 32.png");
            imageList1.Images.SetKeyName(108, "Vision Test Schdule.png");
            imageList1.Images.SetKeyName(109, "wallpaper.jpg");
            imageList1.Images.SetKeyName(110, "WallPaper2.jpg");
            imageList1.Images.SetKeyName(111, "Woman 32.png");
            imageList1.Images.SetKeyName(112, "Written Test 32 Sechdule.png");
            imageList1.Images.SetKeyName(113, "Written Test 32.png");
            imageList1.Images.SetKeyName(114, "Written Test 512.png");
            // 
            // FrmMain
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(2172, 918);
            Controls.Add(menuStrip1);
            IsMdiContainer = true;
            MainMenuStrip = menuStrip1;
            Name = "FrmMain";
            Text = "Main Form";
            FormClosing += FrmMain_FormClosing_1;
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private MenuStrip menuStrip1;
        private ToolStripMenuItem applicationsToolStripMenuItem;
        private ToolStripMenuItem peopleToolStripMenuItem;
        private ToolStripMenuItem driversToolStripMenuItem;
        private ToolStripMenuItem usersToolStripMenuItem;
        private ToolStripMenuItem accountSettingsToolStripMenuItem;
        public ImageList imageList1;
        private ToolStripMenuItem currentUserInfoToolStripMenuItem;
        private ToolStripMenuItem changePasswordToolStripMenuItem;
        private ToolStripMenuItem signOutToolStripMenuItem;
        private ToolStripMenuItem drivingLicensesServicesToolStripMenuItem;
        private ToolStripMenuItem manageApplicationsToolStripMenuItem;
        private ToolStripMenuItem detainLicenseToolStripMenuItem;
        private ToolStripMenuItem manageApplicationTypesToolStripMenuItem;
        private ToolStripMenuItem manageTestTypesToolStripMenuItem;
        private ToolStripMenuItem newDrivingLicenseToolStripMenuItem;
        private ToolStripMenuItem renewDrivingLicenseToolStripMenuItem;
        private ToolStripMenuItem replacementForLostOrDamagedLicenseToolStripMenuItem;
        private ToolStripMenuItem releasDetainedDrivingLicenseToolStripMenuItem;
        private ToolStripMenuItem localLicenseToolStripMenuItem;
        private ToolStripMenuItem internationalLicenseToolStripMenuItem;
        private ToolStripMenuItem retakeTestToolStripMenuItem;
        private ToolStripMenuItem localDrivingLicenseApplicationsToolStripMenuItem;
        private ToolStripMenuItem internationalLicenseApplicationsToolStripMenuItem;
        private ToolStripMenuItem manageDetainedLicensesToolStripMenuItem;
        private ToolStripMenuItem detainLicenseToolStripMenuItem1;
        private ToolStripMenuItem releaseDetainedLicenseToolStripMenuItem;
    }
}
