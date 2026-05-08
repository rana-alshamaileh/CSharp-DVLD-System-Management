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
    public partial class frmManageUsers : Form
    {
        public frmManageUsers()
        {
            InitializeComponent();
        }
       static DataTable _dtAllUsers;
        DataTable _dtUsersDisplay;
        void _RefreshUsersList()
        {
            _dtAllUsers = clsUser.GetAllUsers();
            if (_dtAllUsers != null )
            {
                _dtUsersDisplay = _dtAllUsers.DefaultView.ToTable(false, "UserID", "PersonID", "FullName", "UserName", "IsActive");
                dgvManageUsers.DataSource = _dtUsersDisplay;
                lblRecordsCount.Text = "#Record: " + _dtAllUsers.Rows.Count;
            }
        }
        private void frmManageUsers_Load(object sender, EventArgs e)
        {
            cbFilterBy.SelectedIndex = 0;
            _RefreshUsersList();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void editToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int SelectedPersonID = (int)dgvManageUsers.CurrentRow.Cells["UserID"].Value;

            Form frm = new frmAddEditUsers(SelectedPersonID);

            frm.ShowDialog();

            _RefreshUsersList();
        }

        private void phoneCallToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            MessageBox.Show("This process will be handled soon.", "Call", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        private void txtFilterValue_TextChanged(object sender, EventArgs e)
        {
            string FilterColumn = "";
            switch (cbFilterBy.Text)
            {
                case "Person ID":
                    FilterColumn = "PersonID";
                    break;
                case "User ID":
                    FilterColumn = "UserID";
                    break;
                case "Full Name":
                    FilterColumn = "FullName";
                    break;
                case "User Name":
                    FilterColumn = "UserName";
                    break;
                case "Is Active":
                    FilterColumn = "IsActive";
                    break;
                default:
                    FilterColumn = "None";
                    break;
            }
            if (txtFilterValue.Text.Trim() == "" || FilterColumn == "None")
            {
                _dtUsersDisplay.DefaultView.RowFilter = "";
                lblRecordsCount.Text = "# Records: " + _dtUsersDisplay.DefaultView.Count.ToString();
                return;
            }

            if (FilterColumn == "PersonID" || FilterColumn == "UserID")
                _dtUsersDisplay.DefaultView.RowFilter = string.Format("[{0}] = {1}", FilterColumn, txtFilterValue.Text.Trim());
            else
                _dtUsersDisplay.DefaultView.RowFilter = string.Format("[{0}] LIKE '{1}%'", FilterColumn, txtFilterValue.Text.Trim());
            lblRecordsCount.Text = "# Records: " + _dtUsersDisplay.DefaultView.Count.ToString();
        }

        private void phoneCallToolStripMenuItem_Click(object sender, EventArgs e)
        {
            MessageBox.Show("This process will be handled soon.", "Email", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        private void btnAddUser_Click(object sender, EventArgs e)
        {
            frmAddEditUsers frm  = new frmAddEditUsers(-1);
            frm.ShowDialog();
            frmManageUsers_Load(null,  null);  
        }

        private void addNewPersonToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmAddEditUsers frm = new frmAddEditUsers(-1);
            frm.ShowDialog();
            _RefreshUsersList();
        }

        private void deleteToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Are you sure you want to delete this user?", "Confirm Delete", MessageBoxButtons.OKCancel, MessageBoxIcon.Question) == DialogResult.OK)
            {
                int UserID = (int)dgvManageUsers.CurrentRow.Cells["UserID"].Value;

                if (clsUser.DeleteUser(UserID))
                {
                    MessageBox.Show("User Deleted Successfully.");
                    _RefreshUsersList();
                }
                else
                {
                    MessageBox.Show("User was not deleted because he has data linked to other systems.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void showDetailsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int SelectedPersonID = (int)dgvManageUsers.CurrentRow.Cells["UserID"].Value;
            frmUserInfo frm = new frmUserInfo(SelectedPersonID);

            frm.ShowDialog();
        }

        private void sendEmailToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int SelectedPersonID = (int)dgvManageUsers.CurrentRow.Cells["UserID"].Value;
            frmChangePassword frm = new frmChangePassword(SelectedPersonID);
            frm.ShowDialog();
        }

        private void cbFilterBy_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbFilterBy.Text == "Is Active")
            {
                txtFilterValue.Visible = false;
                cbIsActive.Visible = true;
                cbIsActive.Focus();
                cbIsActive.SelectedIndex = 0;
            }
            else
            {
                txtFilterValue.Visible = (txtFilterValue.Text != "None");
                cbIsActive.Visible = false;
                txtFilterValue.Text = "";
            }
        }

        private void cbIsActive_SelectedIndexChanged(object sender, EventArgs e)
        {
            string FilterColumn = "IsActive";
            string FilterValue = cbIsActive.Text;

            switch (FilterValue)
            {
                case "All":
                    _dtUsersDisplay.DefaultView.RowFilter = "";
                    break;
                case "Yes":
                    _dtUsersDisplay.DefaultView.RowFilter = string.Format("[{0}] = 1", FilterColumn);
                    break;
                case "No":
                    _dtUsersDisplay.DefaultView.RowFilter = string.Format("[{0}] = 0", FilterColumn);
                    break;
            }

            lblRecordsCount.Text = _dtUsersDisplay.DefaultView.Count.ToString();
        }
    }
}
