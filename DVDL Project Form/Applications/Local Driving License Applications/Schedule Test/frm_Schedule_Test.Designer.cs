namespace DVDL_Project.Applications.Schedule_Test
{
    partial class frm_Schedule_Test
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
            this.user_Control_Schedule_Test1 = new DVDL_Project.Test.Control.User_Control_Schedule_Test();
            this.btnClose = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // user_Control_Schedule_Test1
            // 
            this.user_Control_Schedule_Test1.BackColor = System.Drawing.Color.Transparent;
            this.user_Control_Schedule_Test1.Location = new System.Drawing.Point(12, 12);
            this.user_Control_Schedule_Test1.Name = "user_Control_Schedule_Test1";
            this.user_Control_Schedule_Test1.Size = new System.Drawing.Size(632, 785);
            this.user_Control_Schedule_Test1.TabIndex = 0;
            this.user_Control_Schedule_Test1.TestTypeID = Business_Layer_DVLD.clsTestType.enTestType.VisionTest;
            // 
            // btnClose
            // 
            this.btnClose.Font = new System.Drawing.Font("Calisto MT", 10.2F, System.Drawing.FontStyle.Bold);
            this.btnClose.ForeColor = System.Drawing.Color.DarkRed;
            this.btnClose.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.btnClose.Location = new System.Drawing.Point(252, 803);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(152, 41);
            this.btnClose.TabIndex = 92;
            this.btnClose.Text = "Close";
            this.btnClose.UseVisualStyleBackColor = true;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // frm_Schedule_Test
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = global::DVDL_Project.Properties.Resources._1795069939132;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(653, 848);
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.user_Control_Schedule_Test1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
            this.Name = "frm_Schedule_Test";
            this.Text = "frm_Schedule_Test";
            this.Load += new System.EventHandler(this.frm_Schedule_Test_Load);
            this.ResumeLayout(false);

        }

        #endregion

        private Test.Control.User_Control_Schedule_Test user_Control_Schedule_Test1;
        private System.Windows.Forms.Button btnClose;
    }
}