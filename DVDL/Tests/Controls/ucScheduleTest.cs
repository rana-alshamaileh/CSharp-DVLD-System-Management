using DVDL.Properties;
using DVDLBussinessLayer;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Resources;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DVDL
{
    public partial class ucScheduleTest : UserControl
    {
        public ucScheduleTest()
        {
            InitializeComponent();
        }
        public enum enMode { AddNew = 0, Update = 1 };
        enMode _Mode = enMode.AddNew;
        public enum enCreationMode { FirstTimeSchedule =  0, RetakeTestSchedule = 1 };
        enCreationMode _CreationMode = enCreationMode.FirstTimeSchedule;

        clsTestTypes.enTestType _TestTypeID = clsTestTypes.enTestType.Vision;
        clsLoacalDrivingLicenseApplication _LoaclDrivingLicenseApplication;
        int _LoaclDrivingLicenseApplicationID = -1;
        clsTestAppointments _TestAppointment;
        int _TestAppointmentID = -1;
        public clsTestTypes.enTestType TestTypeID
        {
            get
            {
                return _TestTypeID;
            }
            set
            {
                _TestTypeID = value;
                switch( _TestTypeID )
                {
                    case clsTestTypes.enTestType.Vision:
                        {
                            gbTestType.Text = "Vision Test";
                            pbTestType.Image = Resources.Vision_512;
                            break;
                        }
                    case clsTestTypes.enTestType.Written:
                        {
                            gbTestType.Text = "Written Test";
                            pbTestType.Image = Resources.Written_Test_512;
                            break;
                        }
                    case clsTestTypes.enTestType.Street:
                        {
                            gbTestType.Text = "Street Test";
                            pbTestType.Image = Resources.driving_test_512;
                            break;
                        }
                }
            }
        }
        bool _HandelActiveTestAppointmentConstraint()
        {
            if (_Mode == enMode.AddNew && clsLoacalDrivingLicenseApplication.IsThereAnActiveScheduledTest(_LoaclDrivingLicenseApplicationID, (int)_TestTypeID))
            {
                lblUserMessage.Text = "User alreadey have an active appointment for this test";
                btnSave.Enabled = false;
                dtpTestDate.Enabled = false;
                return false;
            }
            return true;
        }
        bool _HandelAppointmentLockedConstraint()
        {
            if (_TestAppointment.IsLocked)
            {
                lblUserMessage.Visible = true;
                lblUserMessage.Text = "User already sat for the test, appointment locked";
                btnSave.Enabled = false;
                dtpTestDate.Enabled = false;
                return false;
            }
            lblUserMessage.Visible = false; 
            return true;
        }
        bool _HandlePreviousTestConstraint()
        {
            switch (_TestTypeID)
            {
                case clsTestTypes.enTestType.Vision:
                    lblUserMessage.Visible = false;
                    btnSave.Enabled = true;
                    dtpTestDate.Enabled = true;
                    return true;

                case clsTestTypes.enTestType.Written:
                    if (!_LoaclDrivingLicenseApplication.DoesPassTestType((int)clsTestTypes.enTestType.Vision))
                    {
                        lblUserMessage.Text = "Cannot Schedule: Vision Test must be passed first!";
                        lblUserMessage.Visible = true;
                        btnSave.Enabled = false;
                        dtpTestDate.Enabled = false;
                        return false;
                    }
                    else
                    {
                        lblUserMessage.Visible = false;
                        btnSave.Enabled = true;
                        dtpTestDate.Enabled = true;
                        return true;
                    }

                case clsTestTypes.enTestType.Street:
                    if (!_LoaclDrivingLicenseApplication.DoesPassTestType((int)clsTestTypes.enTestType.Written))
                    {
                        lblUserMessage.Text = "Cannot Schedule: Written Test must be passed first!";
                        lblUserMessage.Visible = true;
                        btnSave.Enabled = false;
                        dtpTestDate.Enabled = false;
                        return false;
                    }
                    else
                    {
                        lblUserMessage.Visible = false;
                        btnSave.Enabled = true;
                        dtpTestDate.Enabled = true;
                        return true;
                    }

                default:
                    return true;
            }
        }
        private bool _HandleRetakeApplication()
        {
            if (_Mode == enMode.AddNew && _CreationMode == enCreationMode.RetakeTestSchedule)
            {
                clsApplication Application = new clsApplication();

                Application.ApplicantPersonID = _LoaclDrivingLicenseApplication.ApplicantPersonID;
                Application.ApplicationDate = DateTime.Now;
                Application.ApplicationTypeID = (int)clsApplication.enApplicationType.RetakeTest;
                Application.ApplicationStatus = clsApplication.enStatus.Completed;
                Application.LastStatusDate = DateTime.Now;

                Application.PaidFees = clsApplicationTypes.Find((int)clsApplication.enApplicationType.RetakeTest).ApplicationFees;
                Application.CreatedByUserID = clsGlobal.CurrentUser.UserID;

                if (!Application.Save())
                {
                    _TestAppointment.RetakeTestApplicationID = -1;
                    MessageBox.Show("Faild to Create application", "Faild", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return false;
                }

                _TestAppointment.RetakeTestApplicationID = Application.ApplicationID;
            }
            else
            {
                _TestAppointment.RetakeTestApplicationID = -1;
            }

            return true;
        }
        bool _LoadTestAppointmentData()
        {
            _TestAppointment = clsTestAppointments.Find((int)_TestAppointmentID);
            if ( _TestAppointment == null )
            {
                MessageBox.Show("Error: No application with ID " + _TestAppointmentID, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error );
                btnSave.Enabled = false;
                return false;
            }
            lblFees.Text = _TestAppointment.PaidFees.ToString();
            // we compare the current date with the appointment date to set min date
            if (DateTime.Compare(DateTime.Now, _TestAppointment.AppointmentDate)<0)
                dtpTestDate.MinDate = DateTime.Now;
            else
                dtpTestDate.MinDate = _TestAppointment.AppointmentDate;
            dtpTestDate.Value = _TestAppointment.AppointmentDate;
            if (_TestAppointment.RetakeTestApplicationID == -1)
            {
                lblRAppFees.Text = "0";
                lblRTestAppID.Text = "N/A";
            }
            else
            {
                lblRAppFees.Text = _TestAppointment.RetakeTestApplicationInfo.PaidFees.ToString();
                gbRetakeTestInfo.Enabled = true;
                lblTitle.Text = "Schedual Test";
                lblRTestAppID.Text = _TestAppointment.RetakeTestApplicationID.ToString();
            }
            return true;
        }
        public void LoadInfo(int LocalDrivingLicenseID, int AppointmentID = -1)
        {
            if (AppointmentID == -1)
                _Mode = enMode.AddNew;
            else
                _Mode = enMode.Update;
            _LoaclDrivingLicenseApplicationID = LocalDrivingLicenseID;
            _TestAppointmentID = AppointmentID;
            _LoaclDrivingLicenseApplication = clsLoacalDrivingLicenseApplication.FindByLocalDrivingLicenseAppID(_LoaclDrivingLicenseApplicationID);
            if (_LoaclDrivingLicenseApplication == null)
            {
                MessageBox.Show("Error: No local driving license application with ID: " + _LoaclDrivingLicenseApplicationID, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                btnSave.Enabled = false;
                return;
            }
            if (_LoaclDrivingLicenseApplication.DoesAttendTestType((int)_TestTypeID))
                _CreationMode = enCreationMode.RetakeTestSchedule;
            else
                _CreationMode = enCreationMode.FirstTimeSchedule;
            if (_CreationMode == enCreationMode.RetakeTestSchedule)
            {
                lblRAppFees.Text = clsApplicationTypes.Find((int)clsApplication.enApplicationType.RetakeTest).ApplicationFees.ToString();
                gbRetakeTestInfo.Enabled = true;
                lblTitle.Text = "Schedual Test";
                lblRTestAppID.Text = "0";
            }
            else
            {
                gbRetakeTestInfo.Enabled = false;
                lblTitle.Text = "Schedual Test";
                lblRTestAppID.Text = "N/A";
                lblRAppFees.Text = "0";
            }
            lblDLAppID.Text = _LoaclDrivingLicenseApplication.LocalDrivingLicenseApplicationID.ToString();
            lblDClass.Text = clsLicenceClass.Find(_LoaclDrivingLicenseApplication.LicenseClassID).ClassName;
            lblName.Text = _LoaclDrivingLicenseApplication.PersonInfo.FirstName + " " + _LoaclDrivingLicenseApplication.PersonInfo.LastName;
            lblTrail.Text = _LoaclDrivingLicenseApplication.TotalTrialsPerTest((int)_TestTypeID).ToString();
            if (_Mode == enMode.AddNew)
            {
                lblFees.Text = clsTestTypes.Find((int)_TestTypeID).TestTypeFees.ToString();
                dtpTestDate.MinDate = DateTime.Now;
                lblRTestAppID.Text = "N/A";
                _TestAppointment = new clsTestAppointments();
            }
            else
            {
                if (!_LoadTestAppointmentData())
                return;
            }
            lblTotalFees.Text = (Convert.ToSingle(lblFees.Text) + Convert.ToSingle(lblRAppFees.Text)).ToString();
            if (!_HandelActiveTestAppointmentConstraint())
                return;
            if (!_HandelAppointmentLockedConstraint())
                return;
            if (!_HandlePreviousTestConstraint())
                return;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (!_HandleRetakeApplication())
            {
                return;
            }

            _TestAppointment.TestTypeID = (int)_TestTypeID;
            _TestAppointment.LocalDrivingLicenseApplicationID = _LoaclDrivingLicenseApplicationID;
            _TestAppointment.AppointmentDate = dtpTestDate.Value;
            _TestAppointment.PaidFees = Convert.ToDecimal(lblFees.Text);
            _TestAppointment.CreatedByUserID = clsGlobal.CurrentUser.UserID;
            if (_TestAppointment.Save())
            {
                _Mode = enMode.Update;

                MessageBox.Show("Data Saved Successfully.", "Saved",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                 btnSave.Enabled = false;
            }
            else
                MessageBox.Show("Error: Data Is not Saved Successfully.", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
    }
    }
}
