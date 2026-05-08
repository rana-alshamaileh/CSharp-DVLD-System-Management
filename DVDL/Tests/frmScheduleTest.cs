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
    public partial class frmScheduleTest : Form
    {
        int _LocalDrivingLicenseApplicationID = -1;
        clsTestTypes.enTestType _TestTypeID = clsTestTypes.enTestType.Vision;
        int _AppointmentID = -1;
        public frmScheduleTest(int localDrivingLicenseApplicationID, clsTestTypes.enTestType testTypeID, int appontmentID = -1)
        {
            InitializeComponent();
            _LocalDrivingLicenseApplicationID = localDrivingLicenseApplicationID;
            _TestTypeID = testTypeID;
            _AppointmentID = appontmentID;
        }

        private void frmScheduleTest_Load(object sender, EventArgs e)
        {
            ucScheduleTest1.TestTypeID = _TestTypeID;
            ucScheduleTest1.LoadInfo(_LocalDrivingLicenseApplicationID, _AppointmentID);
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
