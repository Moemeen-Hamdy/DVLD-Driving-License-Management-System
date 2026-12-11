using Business_Layer_DVLD;
using System;
using System.Windows.Forms;

namespace DVDL_Project.Pepole.Control
{
    public partial class User_Control_Filter_Person : UserControl
    {
        public event Action<int> OnPersonSelected;
        protected virtual void PersonSelected(int personID)
        {
            Action<int> handler = OnPersonSelected;
            if (handler != null)
            {
                handler(personID);
            }
        }
        public User_Control_Filter_Person()
        {
            InitializeComponent();
            cpFilterBy.SelectedIndex = 0;
        }

        private bool _FilterEnabled = true;
        public bool FilterEnabled
        {
            get
            {
                return _FilterEnabled;
            }
            set
            {
                _FilterEnabled = value;
                groupBox1.Enabled = _FilterEnabled;
            }
        }
        private int _PersonID = -1;

        public int PersonID
        {
            get
            {
                return user_Control_People_Info1.PersonID;
            }
        }
        public clsPeople SelectedPersonInfo
        {
            get
            {
                return user_Control_People_Info1.selectedPerson;
            }
        }


        public void LoadPersonInfo(int PersonID)
        {
            cpFilterBy.SelectedIndex = 0;
            textBox1.Text = PersonID.ToString();
            FindBy();
        }
        private void FindBy()
        {
            switch (cpFilterBy.Text)
            {
                case "Person ID":
                    user_Control_People_Info1.LoadPersonInfo(int.Parse(textBox1.Text.Trim()));
                    break;
                case "National No":
                    user_Control_People_Info1.LoadPersonInfo(textBox1.Text);
                    break;
                default:
                    break;

            }
            if (OnPersonSelected != null && FilterEnabled)

                OnPersonSelected(user_Control_People_Info1.PersonID);


        }

        private void cpFilterBy_SelectedIndexChanged(object sender, EventArgs e)
        {
            textBox1.Text = "";
            textBox1.Focus();
        }

        private void btnSearsh_Click(object sender, EventArgs e)
        {
            if (textBox1.Text=="")
            {
                MessageBox.Show("Enter "+cpFilterBy.Text, "Error");
                return;
            }
            FindBy();
        }

        private void user_Control_People_Info1_Load(object sender, EventArgs e)
        {
            cpFilterBy.SelectedIndex = 0;
            textBox1.Focus();
        }

        private void textBox1_Validating(object sender, System.ComponentModel.CancelEventArgs e)
        {
            if (textBox1.Text.Trim() == "")
                return;

            if (string.IsNullOrEmpty(textBox1.Text.Trim()))
            {
                e.Cancel = true;
                errorProvider1.SetError(textBox1, "This Field is required!");
            }
            else
            {
                errorProvider1.SetError(textBox1, null);
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            frmAdd_Edit_People_Info frm = new frmAdd_Edit_People_Info();
            frm.DataBack += DataBackEvent;
            frm.ShowDialog();
        }
        private void DataBackEvent(object sender, int PersonID)
        {

            cpFilterBy.SelectedIndex = 1;
            textBox1.Text = PersonID.ToString();
            user_Control_People_Info1.LoadPersonInfo(PersonID);
        
        }

        private void textBox1_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar==(char)13)
            {
                btnSearsh.PerformClick();
            }
            if (cpFilterBy.Text == "PersonID")
            {
                e.Handled = !char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar);
            }
        }
        public void FilterFocus()
        {
            textBox1.Focus();
        }
    }
}
