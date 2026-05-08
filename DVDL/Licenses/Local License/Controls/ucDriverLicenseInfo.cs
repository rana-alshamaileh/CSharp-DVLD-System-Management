using DVDL.Properties;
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
using System.IO;

namespace DVDL.Licenses.Local_License.Controls
{
    public partial class ucDriverLicenseInfo : UserControl
    {
        int _LicenseID;
        clsLicense _License;
        public ucDriverLicenseInfo()
        {
            InitializeComponent();
        }
        public int LicenseID
        {
           get{ return _LicenseID; }
        }
        public clsLicense SelectedLicenseInfo
            { get{ return _License; } }
        void _FillDriverInfo()
        {
            lblCalss.Text = _License.LicenceInfo.ClassName;
            lblName.Text = _License.DriverInfo.personInfo.FirstName+ " " + _License.DriverInfo.personInfo.SecondName + " " + _License.DriverInfo.personInfo.LastName;
            lblLicenseID.Text = _License.LicenseID.ToString();
            lblNationalNo.Text = _License.DriverInfo.personInfo.NationalNo.ToString();
            lblGender.Text = (_License.DriverInfo.personInfo.Gendor == 0) ? "Male" : "Female";
            lblIssueDate.Text = _License.IssueDate.ToShortDateString();
            lblIssueReason.Text = _License.IssueReason.ToString();
            lblNotes.Text = string.IsNullOrEmpty(_License.Notes) ? "No Notes" : _License.Notes;
            lblIsActive.Text = _License.IsActive ? "Yes" : "No";
            lblDateOfBirth.Text = _License.DriverInfo.personInfo.DateOfBirth.ToShortDateString();
            lblDriverID.Text = _License.DriverID.ToString();
            lblExpirationDate.Text = _License.ExpirationDate.ToShortDateString();
            lblIsDetaned.Text = _License.IsDetained ? "Yes" : "No";

            _LoadPersonImage();
        }
        private void _LoadPersonImage()
        {
            if (_License.DriverInfo.personInfo.ImagePath != "" && _License.DriverInfo.personInfo.ImagePath != null)
                if (File.Exists(_License.DriverInfo.personInfo.ImagePath))
                    pbDriverImage.ImageLocation = _License.DriverInfo.personInfo.ImagePath;
                else
                    MessageBox.Show("Could not found this image", "Error");
            else
                pbDriverImage.Image = (_License.DriverInfo.personInfo.Gendor == 0) ? Resources.Male_512 : Resources.Female_512;
        }
        public void LoadInfo(int LicenseID) 
        {
            _LicenseID = LicenseID;
            _License = clsLicense.Find(_LicenseID);

            if (_License != null)
            {
                _FillDriverInfo();
            }
            else
            {
                _LicenseID = -1;
                MessageBox.Show("No License with ID: " + LicenseID, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
        }
    }
}
