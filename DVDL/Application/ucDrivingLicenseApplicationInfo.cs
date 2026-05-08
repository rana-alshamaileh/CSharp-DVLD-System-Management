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
    public partial class ucDrivingLicenseApplicationInfo : UserControl
    {
        clsLoacalDrivingLicenseApplication _LocalDrivingLicense;
        int _DrivingLicenseID;
        public int DrivingLicenseID
        {
            get { return _DrivingLicenseID; }
        }
        void _FillLocalDrivingLicenseInfo()
        {
            lblDLAppID.Text = _LocalDrivingLicense.LocalDrivingLicenseApplicationID.ToString();
            lblAppForLicense.Text = clsLicenceClass.Find(_LocalDrivingLicense.LicenseClassID).ClassName;
            // lblPassedTest.Text = ???
            lblID.Text = _LocalDrivingLicense.ApplicationID.ToString();
            lblStatus.Text = _LocalDrivingLicense.StatusText;
            lblStatusDate.Text = _LocalDrivingLicense.LastStatusDate.ToShortDateString();
            lblFees.Text = _LocalDrivingLicense.PaidFees.ToString();
            lblType.Text = clsApplicationTypes.Find(_LocalDrivingLicense.ApplicationTypeID).ApplicationTypeTitle;
            lblApplicant.Text = _LocalDrivingLicense.PersonInfo.FirstName + " " + _LocalDrivingLicense.PersonInfo.LastName;
            lblDate.Text = _LocalDrivingLicense.ApplicationDate.ToShortDateString();
            lblCreatedBy.Text = _LocalDrivingLicense.CreatedByUserInfo.UserName;
        }
        public void LoadInfo(int DrivingLicenseID)
        {
            _DrivingLicenseID = DrivingLicenseID;
            _LocalDrivingLicense = clsLoacalDrivingLicenseApplication.FindByLocalDrivingLicenseAppID(DrivingLicenseID);
            if (_LocalDrivingLicense == null)
            {
                MessageBox.Show("No local Driving license with ID = " + DrivingLicenseID, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            _FillLocalDrivingLicenseInfo();
        }
        public ucDrivingLicenseApplicationInfo()
        {
            InitializeComponent();
        }

        private void llLicenseInfo_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {

        }

        private void llViewPersonInfo_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            frmPersonInfo frm  = new frmPersonInfo(_LocalDrivingLicense.ApplicantPersonID);
            frm.ShowDialog();
        }
    }
}
