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
    public partial class frmDetainLicenseApplication : Form
    {
        int _LicenseID;
        int _DetainID;
        clsDetainedLicense _Detained;
        public frmDetainLicenseApplication()
        {
            InitializeComponent();
        }

        private void frmDetainLicenseApplication_Load(object sender, EventArgs e)
        {
            ucDriverLicense_nfoWithFilter1.txtLicenseIDFocus();
            
        }
        
        //private void ucDriverLicense_nfoWithFilter1_OnLicenseSelected(int obj)//
        //{
        //    _LicenseID = obj;
        //    lblLicenseID.Text = _LicenseID.ToString();

        //    if (_LicenseID == -1)
        //    {
        //        btnDetain.Enabled = false;
        //        return;
        //    }

        //    bool IsDetained = ucDriverLicense_nfoWithFilter1.SelectedLicenseInfo.IsDetained;

        //    if (IsDetained)
        //    {
        //        MessageBox.Show("Selected license is already detained, choose another one.", "Not Allowed", MessageBoxButtons.OK, MessageBoxIcon.Error);
        //        btnDetain.Enabled = false;
        //        return;
        //    }

        //    lblDetainDate.Text = DateTime.Now.ToShortDateString();
        //    lblCreatedBy.Text = clsGlobal.CurrentUser.UserName;
        //    btnDetain.Enabled = true;
        //}

        private void btnDetain_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtFineFees.Text))
            {
                MessageBox.Show("Please enter fine fees!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtFineFees.Focus();
                return;
            }

            if (MessageBox.Show("Are you sure you want to Detain the license?", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.No)
                return;

          _DetainID = ucDriverLicense_nfoWithFilter1.SelectedLicenseInfo.Detain(Convert.ToSingle(txtFineFees.Text), clsGlobal.CurrentUser.UserID);

            if (_DetainID != -1)
            {
                btnDetain.Enabled = false;
                ucDriverLicense_nfoWithFilter1.FilterEnabled = false;
                lblDetainID.Text = _DetainID.ToString();
                MessageBox.Show("License Detained Successfully with ID = " + _DetainID, "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

            }
            else
            {
                MessageBox.Show("Failed to Detain the License", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void txtFineFees_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && (e.KeyChar != '.'))
            {
                e.Handled = true;
            }
        }

        private void ucDriverLicense_nfoWithFilter1_OnLicenseSelected_1(int obj)
        {
            _LicenseID = obj;
            lblLicenseID.Text = _LicenseID.ToString();

            if (_LicenseID == -1)
            {
                btnDetain.Enabled = false;
                return;
            }

            bool IsDetained = ucDriverLicense_nfoWithFilter1.SelectedLicenseInfo.IsDetained;

            if (IsDetained)
            {
                MessageBox.Show("Selected license is already detained, choose another one.", "Not Allowed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                btnDetain.Enabled = false;
                return;
            }

            lblDetainDate.Text = DateTime.Now.ToShortDateString();
            lblCreatedBy.Text = clsGlobal.CurrentUser.UserName;
            btnDetain.Enabled = true;
        }
    }
}
