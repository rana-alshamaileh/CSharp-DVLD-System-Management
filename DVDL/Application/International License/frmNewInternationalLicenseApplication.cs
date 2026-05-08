using DVDL.Licenses.Local_License;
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

namespace DVDL.Application.International_License
{
    public partial class frmNewInternationalLicenseApplication : Form
    {
        public frmNewInternationalLicenseApplication()
        {
            InitializeComponent();
        }
        int _SelectedLicenseID = -1;
        clsLicense _SelectedLicenseInfo;
        int _InternationalLicenseID = -1;
        private void frmNewInternationalLicenseApplication_Load(object sender, EventArgs e)
        {
            lblApplicationDate.Text = DateTime.Now.ToShortDateString();
            lblIssueDate.Text = DateTime.Now.ToShortDateString();
            decimal ApplicationFees = clsApplicationTypes.Find((int)clsApplication.enApplicationType.NewInternationalLicense).ApplicationFees;
            lblFees.Text = ApplicationFees.ToString();
            lblCreatedBy.Text = clsGlobal.CurrentUser.UserName;

            btnIssue.Enabled = false;
        }

        private void ucDriverLicense_nfoWithFilter1_OnLicenseSelected(int obj)
        {
           
            _SelectedLicenseID = obj;
            lblLocalLicenseID.Text = _SelectedLicenseID.ToString();

            if (_SelectedLicenseID == -1)
            {
                btnIssue.Enabled = false;
                return;
            }

            _SelectedLicenseInfo = ucDriverLicense_nfoWithFilter1.SelectedLicenseInfo;

            
            if (_SelectedLicenseInfo.LicenseClass != 3)
            {
                MessageBox.Show("You can only issue an International license for Class 3 Local Licenses.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                btnIssue.Enabled = false;
                return;
            }
            if (!_SelectedLicenseInfo.IsActive)
            {
                MessageBox.Show("The selected local license is not active.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                btnIssue.Enabled = false;
                return;
            }
            if (_SelectedLicenseInfo.ExpirationDate < DateTime.Now)
            {
                MessageBox.Show("The selected local license is expired.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                btnIssue.Enabled = false;
            }
            int ActiveInternationalLicenseID = clsInternationalLicense.GetActiveInternationalLicenseIDByDriverID(_SelectedLicenseInfo.DriverID);
            if (ActiveInternationalLicenseID != -1)
            {
                MessageBox.Show("This driver already has an active International license with ID = " + ActiveInternationalLicenseID, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                btnIssue.Enabled = false;
               // llShowInternationalLicenseInfo.Enabled = true;
                _InternationalLicenseID = ActiveInternationalLicenseID;
                return;
            }

            btnIssue.Enabled = true;
           // llShowInternationalLicenseInfo.Enabled = false;
        }

        private void btnIssue_Click(object sender, EventArgs e)
        {

            int ActiveInternationalLicenseID = clsInternationalLicense.GetActiveInternationalLicenseIDByDriverID(_SelectedLicenseInfo.DriverID);

            if (ActiveInternationalLicenseID != -1)
            {
                MessageBox.Show("Person already has an active international license with ID = " + ActiveInternationalLicenseID,
                                "Not Allowed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            clsInternationalLicense InternationalLicense = new clsInternationalLicense();

            InternationalLicense.ApplicantPersonID = _SelectedLicenseInfo.DriverInfo.PersonID;
            InternationalLicense.ApplicationDate = DateTime.Now;
            InternationalLicense.ApplicationStatus = clsApplication.enStatus.Completed;
            InternationalLicense.LastStatusDate = DateTime.Now;

            InternationalLicense.PaidFees = clsApplicationTypes.Find((int)clsApplication.enApplicationType.NewInternationalLicense).ApplicationFees;
            InternationalLicense.CreatedByUserID = clsGlobal.CurrentUser.UserID;

            InternationalLicense.DriverID = _SelectedLicenseInfo.DriverID;
            InternationalLicense.IssuedUsingLocalLicenseID = _SelectedLicenseInfo.LicenseID;
            InternationalLicense.IssueDate = DateTime.Now;
            InternationalLicense.ExpirationDate = DateTime.Now.AddYears(1);
            InternationalLicense.IsActive = true;

            if (InternationalLicense.Save())
            {
                lblILLicenseID.Text = InternationalLicense.InternationalLicenseID.ToString();
                lblILAppID.Text = InternationalLicense.ApplicationID.ToString();

                MessageBox.Show("International License Issued Successfully with ID = " + InternationalLicense.InternationalLicenseID,
                                "Succeeded", MessageBoxButtons.OK, MessageBoxIcon.Information);

                btnIssue.Enabled = false;
            }
            else
            {
                MessageBox.Show("Failed to issue international license", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
    
}
