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
    public partial class frmChangePassword : Form
    {
        clsUser _User;
        int _UserID;
        public frmChangePassword(int UserID)
        {
            InitializeComponent();
            _UserID = UserID;
        }

        private void txtCurrentPassword_Validating(object sender, CancelEventArgs e)
        {
           // if (_User == null) return;
            if (txtCurrentPassword.Text != _User.Password)
                errorProvider1.SetError(txtCurrentPassword, "Current password is wrong");
            else
                errorProvider1.SetError(txtCurrentPassword, "");
        }

        private void txtNewPassword_Validating(object sender, CancelEventArgs e)
        {
            if (string.IsNullOrEmpty(txtNewPassword.Text))
                errorProvider1.SetError(txtNewPassword, "Password is required!");
            else
                errorProvider1.SetError(txtNewPassword, "");
        }

        private void txtConfirmPassword_Validating(object sender, CancelEventArgs e)
        {
            if ( txtConfirmPassword.Text!= txtNewPassword.Text.Trim())
                errorProvider1.SetError(txtConfirmPassword, "Password confirmation does not match the password");
            else
                errorProvider1.SetError(txtConfirmPassword, "");
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (!this.ValidateChildren())
            {
                MessageBox.Show("Some fields are not valid!, put the mouse over the red icon(s)",

                    "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (clsUser.ChangePassword(_UserID, txtNewPassword.Text))
            {
                MessageBox.Show("Password changed successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.Close();
            }
            else
            {
                MessageBox.Show("Error occurred, password not changed.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void frmChangePassword_Load(object sender, EventArgs e)
        {
            ucUserCard1.ShowUserDetails(_UserID);
            _User = clsUser.FindUser(_UserID);
        }
    }
}
