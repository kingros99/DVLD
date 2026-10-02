namespace UI.Applications.Local_Driving_License
{
    partial class frmPaidFeesDetails
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            ctrlLocalApplicationFeesDetails1 = new UI.Applications.Controls.ctrlLocalApplicationFeesDetails();
            SuspendLayout();
            // 
            // ctrlLocalApplicationFeesDetails1
            // 
            ctrlLocalApplicationFeesDetails1.BackColor = Color.FromArgb(248, 250, 252);
            ctrlLocalApplicationFeesDetails1.Location = new Point(0, -5);
            ctrlLocalApplicationFeesDetails1.Margin = new Padding(3, 4, 3, 4);
            ctrlLocalApplicationFeesDetails1.Name = "ctrlLocalApplicationFeesDetails1";
            ctrlLocalApplicationFeesDetails1.Size = new Size(910, 830);
            ctrlLocalApplicationFeesDetails1.TabIndex = 0;
            // 
            // frmPaidFeesDetails
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(904, 814);
            Controls.Add(ctrlLocalApplicationFeesDetails1);
            Name = "frmPaidFeesDetails";
            Text = "frmPaidFeesDetails";
            Load += frmPaidFeesDetails_Load;
            ResumeLayout(false);
        }

        #endregion

        private Controls.ctrlLocalApplicationFeesDetails ctrlLocalApplicationFeesDetails1;
    }
}