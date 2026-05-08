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
    public partial class frmAddEditUsers : Form
    {
        private int _UserID = -1;
        public enum enMode { AddNew = 0, Update = 1 };
        private enMode _Mode;
        clsUser _User;
        public frmAddEditUsers(int userID)
        {

            InitializeComponent();
            _UserID = userID;

            if (_UserID == -1)
                _Mode = enMode.AddNew;
            else
                _Mode = enMode.Update;
        }

        private bool ValidateRequiredFields()
        {
            bool IsValid = true;
            TextBox[] RequiredTextBoxes = { txtUserName, txtPassword, txtConfirmPassword };

            foreach (TextBox textBox in RequiredTextBoxes)
            {
                if (string.IsNullOrWhiteSpace(textBox.Text))
                {
                    errorProvider1.SetError(textBox, "This field is required");
                    IsValid = false;
                }
                else
                {
                    errorProvider1.SetError(textBox, "");
                }
            }

            if (txtPassword.Text != txtConfirmPassword.Text)
            {
                errorProvider1.SetError(txtConfirmPassword, "Password confirmation does not match.");
                IsValid = false;
            }

            return IsValid;
        }


        private void btnNext_Click(object sender, EventArgs e)
        {
            int selectedPersonID = ucPersonCardWithFilters1.PersonID;

            if (_Mode == enMode.Update && selectedPersonID == -1)
                selectedPersonID = _User.PersonID;

            if (selectedPersonID == -1)
            {
                MessageBox.Show("Please Select a Person", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (_Mode == enMode.AddNew && clsUser.IsUserExistForPersonID(selectedPersonID))
            {
                MessageBox.Show("This person is already a user, please select another person.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            tabPage2.Enabled = true;
            btnSave.Enabled = true;
            tabControl1.SelectedTab = tabPage2;
        }


        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void frmAddEditUsers_Load(object sender, EventArgs e)
        {
            if (_Mode == enMode.AddNew)
            {
                lblTitel.Text = "Add New User";
                _User = new clsUser();

                tabPage2.Enabled = false;

                btnSave.Enabled = false;
            }
            else
            {
                lblTitel.Text = "Update User";
                _User = clsUser.FindByUserID(_UserID);

                if (_User == null) { this.Close(); return; }

                txtUserName.Text = _User.UserName;
                txtPassword.Text = _User.Password;
                txtConfirmPassword.Text = _User.Password;
                cbIsActive.Checked = _User.IsActive;
                lblUserID.Text = _User.UserID.ToString();

                ucPersonCardWithFilters1.LoadPersonInfo(_User.PersonID);
                ucPersonCardWithFilters1.FilterEnableed(); 

                tabPage2.Enabled = true;
                btnSave.Enabled = true;
            }
        }

        private void txtUserName_Validating(object sender, CancelEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtUserName.Text))
                errorProvider1.SetError(txtUserName, "Username is required!");
            else if (_User.UserName != txtUserName.Text && clsUser.IsUserExist(txtUserName.Text))
                errorProvider1.SetError(txtUserName, "Username is already used by another user!");
            else
                errorProvider1.SetError(txtUserName, "");
        }

        private void txtPassword_Validating(object sender, CancelEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtPassword.Text))
                errorProvider1.SetError(txtPassword, "Password is required!");
            else
                errorProvider1.SetError(txtPassword, "");
        }

        private void txtConfirmPassword_Validating(object sender, CancelEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtConfirmPassword.Text))
                errorProvider1.SetError(txtConfirmPassword, "Password is required!");
            else if (txtConfirmPassword.Text != txtPassword.Text)
                errorProvider1.SetError(txtConfirmPassword, "Password confirmation does not match the password");
            else
                errorProvider1.SetError(txtConfirmPassword, "");
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (!ValidateRequiredFields()) return;

            int selectedPersonID = ucPersonCardWithFilters1.PersonID;
            if (_Mode == enMode.Update && selectedPersonID == -1)
                selectedPersonID = _User.PersonID;

            if (selectedPersonID == -1)
            {
                MessageBox.Show("Please select a person first!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            _User.UserName = txtUserName.Text.Trim();
            _User.Password = txtPassword.Text.Trim();
            _User.IsActive = cbIsActive.Checked;
            _User.PersonID = selectedPersonID;

            if (_User.Save())
            {
                _Mode = enMode.Update; 
                lblTitel.Text = "Update User";
                lblUserID.Text = _User.UserID.ToString();
                MessageBox.Show("Data Saved Successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show("Error: Data was not saved.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
     
}
