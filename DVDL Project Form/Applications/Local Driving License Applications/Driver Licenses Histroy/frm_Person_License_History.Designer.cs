namespace DVDL_Project.Applications.Local_Driving_License_Applications.Driver_Licenses_Histroy
{
    partial class frm_Person_License_History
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
            this.lblTitel = new System.Windows.Forms.Label();
            this.btnClose = new System.Windows.Forms.Button();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.user_Control_Driver_Licenses1 = new DVDL_Project.Applications.Local_Driving_License_Applications.Driver_Licenses_Histroy.Control.User_Control_Driver_Licenses();
            this.user_Control_Filter_Person1 = new DVDL_Project.Pepole.Control.User_Control_Filter_Person();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // lblTitel
            // 
            this.lblTitel.AutoSize = true;
            this.lblTitel.BackColor = System.Drawing.Color.Transparent;
            this.lblTitel.Font = new System.Drawing.Font("Segoe UI", 16.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitel.ForeColor = System.Drawing.Color.Navy;
            this.lblTitel.Location = new System.Drawing.Point(373, 9);
            this.lblTitel.Name = "lblTitel";
            this.lblTitel.Size = new System.Drawing.Size(215, 38);
            this.lblTitel.TabIndex = 125;
            this.lblTitel.Text = "License History";
            // 
            // btnClose
            // 
            this.btnClose.BackColor = System.Drawing.Color.Transparent;
            this.btnClose.Font = new System.Drawing.Font("Calisto MT", 10.2F, System.Drawing.FontStyle.Bold);
            this.btnClose.ForeColor = System.Drawing.Color.DarkRed;
            this.btnClose.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.btnClose.Location = new System.Drawing.Point(888, 638);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(135, 49);
            this.btnClose.TabIndex = 126;
            this.btnClose.Text = "Close";
            this.btnClose.UseVisualStyleBackColor = false;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // pictureBox1
            // 
            this.pictureBox1.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.pictureBox1.Image = global::DVDL_Project.Properties.Resources.PersonLicenseHistory_512;
            this.pictureBox1.Location = new System.Drawing.Point(12, 186);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(160, 172);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox1.TabIndex = 124;
            this.pictureBox1.TabStop = false;
            // 
            // user_Control_Driver_Licenses1
            // 
            this.user_Control_Driver_Licenses1.BackColor = System.Drawing.Color.Transparent;
            this.user_Control_Driver_Licenses1.Location = new System.Drawing.Point(12, 441);
            this.user_Control_Driver_Licenses1.Name = "user_Control_Driver_Licenses1";
            this.user_Control_Driver_Licenses1.Size = new System.Drawing.Size(870, 246);
            this.user_Control_Driver_Licenses1.TabIndex = 128;
            // 
            // user_Control_Filter_Person1
            // 
            this.user_Control_Filter_Person1.BackColor = System.Drawing.Color.Transparent;
            this.user_Control_Filter_Person1.FilterEnabled = true;
            this.user_Control_Filter_Person1.Location = new System.Drawing.Point(178, 50);
            this.user_Control_Filter_Person1.Name = "user_Control_Filter_Person1";
            this.user_Control_Filter_Person1.Size = new System.Drawing.Size(857, 412);
            this.user_Control_Filter_Person1.TabIndex = 127;
            this.user_Control_Filter_Person1.OnPersonSelected += new System.Action<int>(this.user_Control_Filter_Person1_OnPersonSelected);
            // 
            // frm_Person_License_History
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = global::DVDL_Project.Properties.Resources._1795069939132;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(1035, 694);
            this.Controls.Add(this.user_Control_Driver_Licenses1);
            this.Controls.Add(this.user_Control_Filter_Person1);
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.lblTitel);
            this.Controls.Add(this.pictureBox1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
            this.Name = "frm_Person_License_History";
            this.Text = "frm_Person_License_History";
            this.Load += new System.EventHandler(this.frm_Person_License_History_Load);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Label lblTitel;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Button btnClose;
        private Pepole.Control.User_Control_Filter_Person user_Control_Filter_Person1;
        private Control.User_Control_Driver_Licenses user_Control_Driver_Licenses1;
    }
}