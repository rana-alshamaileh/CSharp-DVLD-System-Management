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
    public partial class frmAddUpdateLocalDrivingLicenseApplication : Form
    {
        enum enMode { Add =  0, Update = 1 }
        enMode _Mode;
        int _LocalDrivingLicenceID;
        int _SelectedPersonID;
        clsLoacalDrivingLicenseApplication _LoacalDrivingLicenseApplication;
        public frmAddUpdateLocalDrivingLicenseApplication()
        {
            InitializeComponent();
            _Mode = enMode.Add;
        }
        public frmAddUpdateLocalDrivingLicenseApplication(int localDrivingLicenceID)
        {
            InitializeComponent();
            _LocalDrivingLicenceID = localDrivingLicenceID;
            _Mode = enMode.Update;
        }
        void _FillLicenceClassInComboBox()
        {
            DataTable dtLicenseClass = clsLicenceClass.GetAllLicenceClass();
            foreach(DataRow row in  dtLicenseClass.Rows)
            {
                cbLicenseClass.Items.Add(row["ClassName"]);
            }
        }
        void _ResetDefaultValues()
        {
            _FillLicenceClassInComboBox();
            if (_Mode == enMode.Add)
            {
                lblTitel.Text = "New Local Driving License Application";
                this.Text = "New Local Driving License Application";
                _LoacalDrivingLicenseApplication = new clsLoacalDrivingLicenseApplication();
                tabPage2.Enabled = false;
                cbLicenseClass.SelectedIndex = 2;
                lblApplicationFees.Text = clsApplicationTypes.Find(1).ApplicationFees.ToString();
                lblApplicationDate.Text = DateTime.Now.ToShortDateString();
                lblCreatedBy.Text = clsGlobal.CurrentUser.UserName;
            }
            else
            {
                lblTitel.Text = "Update Local Driving License Application";
                this.Text = "Update Local Driving License Application";
                tabPage2.Enabled = true;
                btnSave.Enabled = true;
            }
        }
        void _LoadData()
        {
            ucPersonCardWithFilters1.Enabled = false;
            _LoacalDrivingLicenseApplication = clsLoacalDrivingLicenseApplication.FindByLocalDrivingLicenseAppID(_LocalDrivingLicenceID);
            if (_LoacalDrivingLicenseApplication == null)
            {
                MessageBox.Show("No application with ID: " + _LocalDrivingLicenceID);
                this.Close();
                return;
            }
            ucPersonCardWithFilters1.LoadPersonInfo(_LoacalDrivingLicenseApplication.ApplicantPersonID);
            lblDLApplicationID.Text = _LoacalDrivingLicenseApplication.ApplicationID.ToString();
            lblApplicationDate.Text = _LoacalDrivingLicenseApplication.ApplicationDate.ToShortDateString();
            lblApplicationFees.Text = _LoacalDrivingLicenseApplication.PaidFees.ToString();
            lblCreatedBy.Text = clsUser.FindUser(_LoacalDrivingLicenseApplication.CreatedByUserID).UserName.ToString();
            cbLicenseClass.SelectedIndex = 0;
        }

        private void btnNext_Click(object sender, EventArgs e)
        {
            tabPage2.Enabled = true;
            btnSave.Enabled = true;
            tabControl1.SelectedTab = tabPage2;
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            int LicenseClassID = clsLicenceClass.Find(cbLicenseClass.Text).LicenseClassID;

            if (_Mode == enMode.Add)
            {
                int ActiveApplicationID = clsApplication.GetActiveApplicationIDForLicenseClass(ucPersonCardWithFilters1.PersonID, 1, LicenseClassID);

                if (ActiveApplicationID != -1)
                {
                    MessageBox.Show("Choose another license class, the selected person already has an active application for the selected class with id: " + ActiveApplicationID,
                        "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
            }

            _LoacalDrivingLicenseApplication.ApplicantPersonID = ucPersonCardWithFilters1.PersonID;
            _LoacalDrivingLicenseApplication.ApplicationDate = DateTime.Now;
            _LoacalDrivingLicenseApplication.ApplicationTypeID = 1;
            _LoacalDrivingLicenseApplication.ApplicationStatus = clsApplication.enStatus.New;
            _LoacalDrivingLicenseApplication.LastStatusDate = DateTime.Now; 
            _LoacalDrivingLicenseApplication.PaidFees = Convert.ToDecimal(lblApplicationFees.Text);
            _LoacalDrivingLicenseApplication.CreatedByUserID = clsGlobal.CurrentUser.UserID;
            _LoacalDrivingLicenseApplication.LicenseClassID = LicenseClassID;

            if (_LoacalDrivingLicenseApplication.Save())
            {
                lblDLApplicationID.Text = _LoacalDrivingLicenseApplication.LocalDrivingLicenseApplicationID.ToString();
                _Mode = enMode.Update;
                lblTitel.Text = "Update Local Driving License Application";
                MessageBox.Show("Data Saved Successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
                MessageBox.Show("Error: Data was not saved.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        
        }

        private void frmAddUpdateLocalDrivingLicenseApplication_Load(object sender, EventArgs e)
        {
            _ResetDefaultValues();
            if (_Mode == enMode.Update)
            {
                _LoadData();
            }
        }
    }
}
