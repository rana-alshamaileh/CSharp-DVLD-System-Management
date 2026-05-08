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
    public partial class IssueLicenseForTheFirstTime : Form
    {
        int _LocalDrivingLicenseApplicationID;
        clsLoacalDrivingLicenseApplication _LoacalDrivingLicenseApplication;
        public IssueLicenseForTheFirstTime(int localDrivingLicenseApplicationID)
        {
            InitializeComponent();
            _LocalDrivingLicenseApplicationID = localDrivingLicenseApplicationID;
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnIssue_Click(object sender, EventArgs e)
        {
            int LicenseID = _LoacalDrivingLicenseApplication.IssueLicenseForTheFirstTime(txtNotes.Text, clsGlobal.CurrentUser.UserID);
            if (LicenseID != -1)
            {
                MessageBox.Show("License Issued Successfully with license ID: " + LicenseID, "Succeded", MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
                this.Close();
            }
            else
            {
                MessageBox.Show("License was not issued !", "Faild",MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void IssueLicenseForTheFirstTime_Load(object sender, EventArgs e)
        {
            txtNotes.Focus();
            _LoacalDrivingLicenseApplication = clsLoacalDrivingLicenseApplication.FindByLocalDrivingLicenseAppID(_LocalDrivingLicenseApplicationID);
            if (_LoacalDrivingLicenseApplication == null)
            {
                MessageBox.Show("No application with ID: "+ _LocalDrivingLicenseApplicationID, "Faild", MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                this.Close();
                return;
            }
            if (!_LoacalDrivingLicenseApplication.PassedAllTest())
            {
                MessageBox.Show("Person should pass all tests first " + _LocalDrivingLicenseApplicationID, "Faild", MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                this.Close();
                return;
            }
            int licenseID = _LoacalDrivingLicenseApplication.GetActiveLicenseID();
            if (licenseID != -1)
            {
                MessageBox.Show("Person already has license before with license ID: " + licenseID , "Succeded", MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
                this.Close();
            }
            // after all 
            ucDrivingLicenseApplicationInfo1.LoadInfo(_LocalDrivingLicenseApplicationID);
        }
    }
}
