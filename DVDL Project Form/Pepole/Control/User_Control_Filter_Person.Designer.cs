namespace DVDL_Project.Pepole.Control
{
    partial class User_Control_Filter_Person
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

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.textBox1 = new System.Windows.Forms.TextBox();
            this.cpFilterBy = new System.Windows.Forms.ComboBox();
            this.label1 = new System.Windows.Forms.Label();
            this.errorProvider1 = new System.Windows.Forms.ErrorProvider(this.components);
            this.user_Control_People_Info1 = new DVDL_Project.User_Control_People_Info();
            this.btnAdd = new System.Windows.Forms.Button();
            this.btnSearsh = new System.Windows.Forms.Button();
            this.groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider1)).BeginInit();
            this.SuspendLayout();
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.btnAdd);
            this.groupBox1.Controls.Add(this.btnSearsh);
            this.groupBox1.Controls.Add(this.textBox1);
            this.groupBox1.Controls.Add(this.cpFilterBy);
            this.groupBox1.Controls.Add(this.label1);
            this.groupBox1.Location = new System.Drawing.Point(58, 3);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(727, 79);
            this.groupBox1.TabIndex = 1;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Filter";
            // 
            // textBox1
            // 
            this.textBox1.Location = new System.Drawing.Point(246, 34);
            this.textBox1.Name = "textBox1";
            this.textBox1.Size = new System.Drawing.Size(234, 22);
            this.textBox1.TabIndex = 2;
            this.textBox1.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.textBox1_KeyPress);
            this.textBox1.Validating += new System.ComponentModel.CancelEventHandler(this.textBox1_Validating);
            // 
            // cpFilterBy
            // 
            this.cpFilterBy.FormattingEnabled = true;
            this.cpFilterBy.Items.AddRange(new object[] {
            "Person ID",
            "National No"});
            this.cpFilterBy.Location = new System.Drawing.Point(92, 33);
            this.cpFilterBy.Name = "cpFilterBy";
            this.cpFilterBy.Size = new System.Drawing.Size(148, 24);
            this.cpFilterBy.TabIndex = 1;
            this.cpFilterBy.SelectedIndexChanged += new System.EventHandler(this.cpFilterBy_SelectedIndexChanged);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Calisto MT", 10.2F, System.Drawing.FontStyle.Bold);
            this.label1.Location = new System.Drawing.Point(6, 33);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(80, 20);
            this.label1.TabIndex = 0;
            this.label1.Text = "Filter By :";
            // 
            // errorProvider1
            // 
            this.errorProvider1.ContainerControl = this;
            // 
            // user_Control_People_Info1
            // 
            this.user_Control_People_Info1.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F);
            this.user_Control_People_Info1.Location = new System.Drawing.Point(3, 88);
            this.user_Control_People_Info1.Name = "user_Control_People_Info1";
            this.user_Control_People_Info1.Size = new System.Drawing.Size(851, 322);
            this.user_Control_People_Info1.TabIndex = 2;
            // 
            // btnAdd
            // 
            this.btnAdd.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAdd.Image = global::DVDL_Project.Properties.Resources.round;
            this.btnAdd.Location = new System.Drawing.Point(575, 21);
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.Size = new System.Drawing.Size(49, 45);
            this.btnAdd.TabIndex = 7;
            this.btnAdd.UseVisualStyleBackColor = true;
            this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click);
            // 
            // btnSearsh
            // 
            this.btnSearsh.Cursor = System.Windows.Forms.Cursors.Default;
            this.btnSearsh.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSearsh.Image = global::DVDL_Project.Properties.Resources.user__1_;
            this.btnSearsh.Location = new System.Drawing.Point(520, 21);
            this.btnSearsh.Name = "btnSearsh";
            this.btnSearsh.Size = new System.Drawing.Size(49, 45);
            this.btnSearsh.TabIndex = 6;
            this.btnSearsh.UseVisualStyleBackColor = true;
            this.btnSearsh.Click += new System.EventHandler(this.btnSearsh_Click);
            // 
            // User_Control_Filter_Person
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.user_Control_People_Info1);
            this.Controls.Add(this.groupBox1);
            this.Name = "User_Control_Filter_Person";
            this.Size = new System.Drawing.Size(857, 412);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox textBox1;
        private System.Windows.Forms.ComboBox cpFilterBy;
        private System.Windows.Forms.Button btnSearsh;
        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.ErrorProvider errorProvider1;
        private User_Control_People_Info user_Control_People_Info1;
    }
}
