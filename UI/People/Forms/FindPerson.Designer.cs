using UI.People.Controls;
namespace UI.People.Forms
{
    partial class FindPerson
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
            label1 = new Label();
            ctrlPersonCardWithFilter1 = new ctrlPersonCardWithFilter();
            btnCLose = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.Red;
            label1.Location = new Point(358, 19);
            label1.Name = "label1";
            label1.Size = new Size(182, 41);
            label1.TabIndex = 0;
            label1.Text = "Find Person";
            // 
            // ctrlPersonCardWithFilter1
            // 
            ctrlPersonCardWithFilter1.AutoValidate = AutoValidate.EnableAllowFocusChange;
            ctrlPersonCardWithFilter1.BackColor = Color.White;
            ctrlPersonCardWithFilter1.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            ctrlPersonCardWithFilter1.Location = new Point(13, 87);
            ctrlPersonCardWithFilter1.Margin = new Padding(4, 5, 4, 5);
            ctrlPersonCardWithFilter1.Name = "ctrlPersonCardWithFilter1";
            ctrlPersonCardWithFilter1.Size = new Size(856, 423);
            ctrlPersonCardWithFilter1.TabIndex = 1;
            // 
            // btnCLose
            // 
            btnCLose.BackColor = SystemColors.HighlightText;
            btnCLose.FlatStyle = FlatStyle.Flat;
            btnCLose.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnCLose.Image = Properties.Resources.Close_321;
            btnCLose.ImageAlign = ContentAlignment.MiddleLeft;
            btnCLose.Location = new Point(735, 518);
            btnCLose.Name = "btnCLose";
            btnCLose.Size = new Size(134, 50);
            btnCLose.TabIndex = 2;
            btnCLose.Text = "Close";
            btnCLose.UseVisualStyleBackColor = false;
            btnCLose.Click += btnCLose_Click;
            // 
            // FindPerson
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(898, 595);
            Controls.Add(btnCLose);
            Controls.Add(ctrlPersonCardWithFilter1);
            Controls.Add(label1);
            Name = "FindPerson";
            Text = "FindPerson";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private ctrlPersonCardWithFilter ctrlPersonCardWithFilter1;
        private Button btnCLose;
    }
}