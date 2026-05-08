using DVDL.Properties;
using DVDL.Tests;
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
    public partial class frmTestAppointments : Form
    {
        int _LocalDrivingLicenseID;
        DataTable _dtLicenseTestAppointment;
        clsTestTypes.enTestType _TestTypeID = clsTestTypes.enTestType.Vision;
        public frmTestAppointments(int drivingLicenseID, clsTestTypes.enTestType TestTypeID)
        {
            InitializeComponent();
            _LocalDrivingLicenseID = drivingLicenseID;
            _TestTypeID = TestTypeID;
        }
       
        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        void _LoadTestTypeImageAndTitle()
        {
            switch(_TestTypeID)
            {
                case clsTestTypes.enTestType.Vision:
                    lblTitle.Text = "Vision Test Appointment";
                    picTestType.Image = Resources.Vision_512;
                    break;
                case clsTestTypes.enTestType.Written:
                    lblTitle.Text = "Written Test Appointment";
                    picTestType.Image = Resources.Written_Test_512;
                    break;
                case clsTestTypes.enTestType.Street:
                    lblTitle.Text = "Street Test Appointment";
                    picTestType.Image = Resources.driving_test_512;
                    break;
            }
        }

        private void frmTestAppointments_Load(object sender, EventArgs e)
        {
            _LoadTestTypeImageAndTitle();
            ucDrivingLicenseApplicationInfo1.LoadInfo(_LocalDrivingLicenseID);

            _dtLicenseTestAppointment = clsTestAppointments.GetApplicationTestAppointmentsPerTestType(_LocalDrivingLicenseID, (int)_TestTypeID);

            if (_dtLicenseTestAppointment != null)
            {
                dgvListTestAppointment.DataSource = _dtLicenseTestAppointment;
                lblRecordsCount.Text = "# Records: " + _dtLicenseTestAppointment.Rows.Count.ToString();
            }
            else
            {
                lblRecordsCount.Text = "# Records: 0";
            }
            
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            clsLoacalDrivingLicenseApplication localDrivingLicenseApplication = clsLoacalDrivingLicenseApplication.FindByLocalDrivingLicenseAppID( _LocalDrivingLicenseID );
            if (clsLoacalDrivingLicenseApplication.IsThereAnActiveScheduledTest(_LocalDrivingLicenseID, (int)_TestTypeID))
            {
                MessageBox.Show("Person already have an active appointment for this test , You cannot add new appointment ", "Not allowed", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            clsLoacalDrivingLicenseApplication localApp = clsLoacalDrivingLicenseApplication.FindByLocalDrivingLicenseAppID(_LocalDrivingLicenseID);
            if (localApp.DoesPassTestType((int)_TestTypeID))
            {
                MessageBox.Show("This person already passed this test. You cannot add a new appointment.", "Not allowed",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            frmScheduleTest frm = new frmScheduleTest(_LocalDrivingLicenseID, _TestTypeID);
            frm.ShowDialog();

            frmTestAppointments_Load(null, null);

        }

        private void editToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmScheduleTest frm = new frmScheduleTest(_LocalDrivingLicenseID,_TestTypeID,  (int)dgvListTestAppointment.CurrentRow.Cells[0].Value);
            frm.ShowDialog();
            frmTestAppointments_Load(null, null);
        }

        private void takeTestToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int TestAppointmentID = (int)dgvListTestAppointment.CurrentRow.Cells [0].Value;
            frmTakeTest frm = new frmTakeTest(_LocalDrivingLicenseID, TestAppointmentID, _TestTypeID);
            frm.ShowDialog();
        }
    }
}
