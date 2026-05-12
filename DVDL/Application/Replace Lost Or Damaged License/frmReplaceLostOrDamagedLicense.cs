using System;
using System.Collections.Generic;
using DVDLBussinessLayer;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DVDL.Application.Replace_Lost_Or_Damaged_License
{
    public partial class frmReplaceLostOrDamagedLicense : Form
    {
        int _NewLicenseID = -1;
        int _LicenseID = -1;
        public frmReplaceLostOrDamagedLicense()
        {
            InitializeComponent();
        }
        private void _UpdateApplicationFees()
        {
            if (rbDamagedLicense.Checked)
            {
                this.Text = "Replacement For Damaged License";
                lblTitle.Text = "Replacement For Damaged License";
                lblApplicationFees.Text = clsApplicationTypes.Find((int)clsApplication.enApplicationType.ReplaceDamaged).ApplicationFees.ToString();
            }
            else
            {
                this.Text = "Replacement For Lost License";
                lblTitle.Text = "Replacement For Lost License";
                lblApplicationFees.Text = clsApplicationTypes.Find((int)clsApplication.enApplicationType.ReplaceLost).ApplicationFees.ToString();
            }
        }
        private void frmReplaceLostOrDamagedLicense_Load(object sender, EventArgs e)
        {
            lblApplicationDate.Text = DateTime.Now.ToShortDateString();
            lblCreatedBy.Text = clsGlobal.CurrentUser.UserName;

            rbDamagedLicense.Checked = true;
            _UpdateApplicationFees();
        }

        private void btnIssueReplacement_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Are you sure you want to Replace the license?", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.No)
                return;

            clsLicense.enIssueReason IssueReason = (rbDamagedLicense.Checked) ?
                clsLicense.enIssueReason.ReplacementDamaged : clsLicense.enIssueReason.ReplacementforLost;

            clsLicense NewLicense = ucDriverLicense_nfoWithFilter1.SelectedLicenseInfo.Replace(IssueReason, clsGlobal.CurrentUser.UserID);

            if (NewLicense == null)
            {
                MessageBox.Show("Failed to Replace the License", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            _NewLicenseID = NewLicense.LicenseID;
            lblRLAppID.Text = NewLicense.ApplicationID.ToString();
            lblReplaceLicenseID.Text = _NewLicenseID.ToString();

            MessageBox.Show("License Replaced Successfully with ID =" + _NewLicenseID, "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            btnIssueReplacement.Enabled = false;
            rbDamagedLicense.Enabled = false;
            rbLostLicense.Enabled = false;
            ucDriverLicense_nfoWithFilter1.FilterEnabled = false;
            llShowNewLicenseInfo.Enabled = true;

        }

        private void ucDriverLicense_nfoWithFilter1_OnLicenseSelected(int obj)
        {
            _LicenseID = obj;

            if (_LicenseID == -1)
            {
                btnIssueReplacement.Enabled = false;
                return;
            }
            if (!ucDriverLicense_nfoWithFilter1.SelectedLicenseInfo.IsActive)
            {
                MessageBox.Show("Selected License is not Active, please choose an active license.", "Not Allowed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                btnIssueReplacement.Enabled = false;
                return;
            }

            lblOldLicenseID.Text = _LicenseID.ToString();
            llShowLicenseHistory.Enabled = (_LicenseID != -1);
            lblExpairationDate.Text = ucDriverLicense_nfoWithFilter1.SelectedLicenseInfo.ExpirationDate.ToShortDateString();

            btnIssueReplacement.Enabled = true;
        }

        private void rbDamagedLicense_CheckedChanged(object sender, EventArgs e)
        {
            _UpdateApplicationFees();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void rbLostLicense_CheckedChanged(object sender, EventArgs e)
        {
            _UpdateApplicationFees();
        }
    }
}
