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

namespace DVDL.Tests
{
    public partial class frmTakeTest : Form
    {
        clsTestTypes.enTestType _TestType;
        clsTest _Test;
        int _TetsID;
        int _AppointmentID = -1;
        int _localDrivingLicenseID;
        public frmTakeTest(int localDrivingLicenseID, int AppointmentID, clsTestTypes.enTestType TestType)
        {
            InitializeComponent();
            _localDrivingLicenseID = localDrivingLicenseID;
            _TestType = TestType;
            _AppointmentID = AppointmentID;
        }

        private void frmTakeTest_Load(object sender, EventArgs e)
        {
            ucScheduledTest1.TestTypeID = _TestType;

            ucScheduledTest1.LoadInfo(_AppointmentID);

            ucScheduledTest1.Enabled = false;

            if (ucScheduledTest1.TestAppointmentID == -1)
                btnSave.Enabled = false;
            else
                btnSave.Enabled = true;

            int _testID = ucScheduledTest1.TestID;
            if (_testID != -1)
            {
                btnSave.Enabled = false;
                _Test = clsTest.Find(_testID);

                if (_Test != null)
                {
                    if (_Test.TestResult)
                        rdoPass.Checked = true;
                    else
                        rdoFail.Checked = true;

                    txtNote.Text = _Test.Notes;

                    rdoFail.Enabled = false;
                    rdoPass.Enabled = false;
                    btnSave.Enabled = false;
                }
            }
            else
            {
                _Test = new clsTest();
                btnClose.Enabled = true;
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Are you sure you want to save this test result?", "Confirm", MessageBoxButtons.YesNo) == DialogResult.No)
                return;

            _Test.TestAppointmentID = _AppointmentID;
            if (rdoPass.Checked)
                _Test.TestResult = true;
            else
                _Test.TestResult = false;

            _Test.Notes = txtNote.Text.Trim();
            _Test.CreatedByUserID = clsGlobal.CurrentUser.UserID; 

            if (_Test.Save()) 
            {
                MessageBox.Show("Data Saved Successfully", "Saved", MessageBoxButtons.OK, MessageBoxIcon.Information);
                btnSave.Enabled = false;
            }
            else
                MessageBox.Show("Error: Data was not saved.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    
    }
}
