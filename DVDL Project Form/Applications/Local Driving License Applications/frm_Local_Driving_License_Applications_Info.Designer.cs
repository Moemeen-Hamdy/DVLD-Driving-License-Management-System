namespace DVDL_Project.Applications.Local_Driving_License_Applications
{
    partial class frm_Local_Driving_License_Applications_Info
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
            this.btnClose = new System.Windows.Forms.Button();
            this.user_Control_Local_Driving_License_Application_Info1 = new DVDL_Project.Applications.Local_Driving_License_Applications.Control.User_Control_Local_Driving_License_Application_Info();
            this.SuspendLayout();
            // 
            // btnClose
            // 
            this.btnClose.BackColor = System.Drawing.Color.Transparent;
            this.btnClose.Font = new System.Drawing.Font("Calisto MT", 10.2F, System.Drawing.FontStyle.Bold);
            this.btnClose.ForeColor = System.Drawing.Color.DarkRed;
            this.btnClose.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.btnClose.Location = new System.Drawing.Point(901, 467);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(102, 41);
            this.btnClose.TabIndex = 18;
            this.btnClose.Text = "Close";
            this.btnClose.UseVisualStyleBackColor = false;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // user_Control_Local_Driving_License_Application_Info1
            // 
            this.user_Control_Local_Driving_License_Application_Info1.BackColor = System.Drawing.Color.Transparent;
            this.user_Control_Local_Driving_License_Application_Info1.Location = new System.Drawing.Point(-1, 1);
            this.user_Control_Local_Driving_License_Application_Info1.Name = "user_Control_Local_Driving_License_Application_Info1";
            this.user_Control_Local_Driving_License_Application_Info1.Size = new System.Drawing.Size(1025, 460);
            this.user_Control_Local_Driving_License_Application_Info1.TabIndex = 19;
            // 
            // frm_Local_Driving_License_Applications_Info
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = global::DVDL_Project.Properties.Resources._1795069939132;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(1015, 515);
            this.Controls.Add(this.user_Control_Local_Driving_License_Application_Info1);
            this.Controls.Add(this.btnClose);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
            this.Name = "frm_Local_Driving_License_Applications_Info";
            this.Text = "frm_Local_Driving_License_Applications_Info";
            this.Load += new System.EventHandler(this.frm_Local_Driving_License_Applications_Info_Load);
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.Button btnClose;
        private Control.User_Control_Local_Driving_License_Application_Info user_Control_Local_Driving_License_Application_Info1;
    }
}