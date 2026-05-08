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

namespace DVDL.Application.Release_Detained_License
{
    public partial class frmReleaseDetainedLicense : Form
    {
        int _SelectedLicenseID = -1;
        public frmReleaseDetainedLicense()
        {
            InitializeComponent();
        }
        public frmReleaseDetainedLicense(int LicenseID)
        {
            InitializeComponent();
            _SelectedLicenseID = LicenseID;
            ucDriverLicense_nfoWithFilter1.LoadLicenseInfo(_SelectedLicenseID);
            ucDriverLicense_nfoWithFilter1.FilterEnabled = false;
        }

        private void frmReleaseDetainedLicense_Load(object sender, EventArgs e)
        {

        }

        private void ucDriverLicense_nfoWithFilter1_OnLicenseSelected(int obj)
        {
            _SelectedLicenseID = obj;
            lblLicenseID.Text = _SelectedLicenseID.ToString();
            if (_SelectedLicenseID == 0 )
            {
                return;
            }
            if (!ucDriverLicense_nfoWithFilter1.SelectedLicenseInfo.IsDetained)
            {
                MessageBox.Show("Selected License is not detained, choose another one", "Warining", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            lblApplicationFees.Text = clsApplicationTypes.Find((int)clsApplication.enApplicationType.ReleaseDetained).ApplicationFees.ToString();
            lblCreatedBy.Text = clsGlobal.CurrentUser.UserName;
            lblDetainID.Text = ucDriverLicense_nfoWithFilter1.SelectedLicenseInfo.DetainedInfo.DetainID.ToString();
            lblLicenseID.Text = ucDriverLicense_nfoWithFilter1.SelectedLicenseInfo.DetainedInfo.LicenseID.ToString();
           // lblCreatedBy.Text = ucDriverLicense_nfoWithFilter1.SelectedLicenseInfo.DetainedInfo.de;
           lblDetainDate.Text = ucDriverLicense_nfoWithFilter1.SelectedLicenseInfo.DetainedInfo.DetainDate.ToShortDateString();
            lblFineFees.Text = ucDriverLicense_nfoWithFilter1.SelectedLicenseInfo.DetainedInfo.FineFees.ToString();
            lblTotalFees.Text = ((Convert.ToSingle(clsApplicationTypes.Find((int)clsApplication.enApplicationType.ReleaseDetained).ApplicationFees)) + (Convert.ToSingle(ucDriverLicense_nfoWithFilter1.SelectedLicenseInfo.DetainedInfo.FineFees))).ToString();
            btnRelease.Enabled = true;
        }

        private void btnRelease_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Are you sure you want to release the license?", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.No)
                return;
            int ApplicationID = -1;
            bool IsReleased = ucDriverLicense_nfoWithFilter1.SelectedLicenseInfo.ReleaseDetainedLicense(clsGlobal.CurrentUser.UserID, ref ApplicationID);
            lblApplicationID.Text = ApplicationID.ToString();
            if (!IsReleased)
            {
                MessageBox.Show("Failed to Relese the Detain License", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            MessageBox.Show("Detained License Successfully Released " , "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            btnRelease.Enabled = false;
            ucDriverLicense_nfoWithFilter1.FilterEnabled = false;
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
