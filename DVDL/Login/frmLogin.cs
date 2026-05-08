using DVDLBussinessLayer;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DVDL
{
    public partial class frmLogin : Form
    {
        public frmLogin()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            
            clsUser _User = clsUser.FindByUserNameAndPassword(txtUserName.Text.Trim(), txtPassword.Text.Trim());
            if (_User != null)
            {

                if (!_User.IsActive)
                {
                    MessageBox.Show("Your account is not active. Please contact your Admin to activate it.",
                    "Login Restricted",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Stop);
                    return;
                }
                clsGlobal.CurrentUser = _User;
                this.Hide();
                Form1 frm = new Form1(this);
                frm.ShowDialog();
                txtUserName.Text = "";
                txtPassword.Text = "";
            }
            else
                MessageBox.Show("Invaild Username/Password.", "Wrong", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
