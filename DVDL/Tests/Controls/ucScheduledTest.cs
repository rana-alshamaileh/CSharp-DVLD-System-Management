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
using static DVDLBussinessLayer.clsTestTypes;

namespace DVDL.Tests.Controls
{
    public partial class ucScheduledTest : UserControl
    {
        public ucScheduledTest()
        {
            InitializeComponent();
        }
        public enum enMode { AddNew = 0, Update = 1 };
        enMode _Mode = enMode.AddNew;

        clsTestTypes.enTestType _TestTypeID = clsTestTypes.enTestType.Vision;
        clsLoacalDrivingLicenseApplication _LoaclDrivingLicenseApplication;
        int _LoaclDrivingLicenseApplicationID = -1;
        clsTestAppointments _TestAppointment;
        int _TestAppointmentID = -1;

        public int TestAppointmentID { get { return _TestAppointmentID; } }

        int _TestID = -1;
        public int TestID { get { return _TestID; } }

        public clsTestTypes.enTestType TestTypeID
        {
            get { return _TestTypeID; }
            set
            {
                _TestTypeID = value;
                switch (_TestTypeID)
                {
                    case clsTestTypes.enTestType.Vision:
                        gbTestType.Text = "Vision Test";
                        picTestType.Image = Resources.Vision_512;
                        break;
                    case clsTestTypes.enTestType.Written:
                        gbTestType.Text = "Written Test";
                        picTestType.Image = Resources.Written_Test_512;
                        break;
                    case clsTestTypes.enTestType.Street:
                        gbTestType.Text = "Street Test";
                        picTestType.Image = Resources.driving_test_512;
                        break;
                }
            }
        }

        bool _LoadTestAppointmentData()
        {
            _TestAppointment = clsTestAppointments.Find(_TestAppointmentID);
            if (_TestAppointment == null)
            {
                MessageBox.Show("Error: No Appointment with ID " + _TestAppointmentID, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }

            // تعبئة الرسوم والتاريخ من الكائن المسترجع
            lblFees.Text = _TestAppointment.PaidFees.ToString();

            // بما أنكِ حذفتِ الـ DateTimePicker، سنعرض التاريخ في Label أو نضعه في الـ Control للقراءة فقط
            lblDate.Text = _TestAppointment.AppointmentDate.ToShortDateString();

            _LoaclDrivingLicenseApplicationID = _TestAppointment.LocalDrivingLicenseApplicationID;
            return true;
        }

        bool _HandelActiveTestAppointmentConstraint()
        {
            if (_Mode == enMode.AddNew && clsLoacalDrivingLicenseApplication.IsThereAnActiveScheduledTest(_LoaclDrivingLicenseApplicationID, (int)_TestTypeID))
            {
                //lblUserMessage.Text = "Person already has an active appointment for this test.";
                //lblUserMessage.Visible = true;
                return false;
            }
            return true;
        }

        bool _HandelAppointmentLockedConstraint()
        {
            if (_TestAppointment.IsLocked)
            {
                // إذا كان الموعد مقفلاً، نمنع أي تغييرات
                return false;
            }
            return true;
        }

        public void LoadInfo(int AppointmentID, int LocalDrivingLicenseApplicationID = -1)
        {
            _TestAppointmentID = AppointmentID;
            _LoaclDrivingLicenseApplicationID = LocalDrivingLicenseApplicationID;

            _Mode = (_TestAppointmentID == -1) ? enMode.AddNew : enMode.Update;

            if (_Mode == enMode.Update)
            {
                if (!_LoadTestAppointmentData()) return;

                // جلب الـ TestID لحل خطأ المحاضر
                _TestID = _TestAppointment.TestID;
            }
            else
            {
                _TestID = -1;
                _TestAppointment = new clsTestAppointments();
            }

            _LoaclDrivingLicenseApplication = clsLoacalDrivingLicenseApplication.FindByLocalDrivingLicenseAppID(_LoaclDrivingLicenseApplicationID);

            if (_LoaclDrivingLicenseApplication == null)
            {
                MessageBox.Show("Error: No Application ID: " + _LoaclDrivingLicenseApplicationID, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // تنفيذ التعبئة النهائية للبيانات
            _FillDataToLabels();

            // تطبيق القيود
            _HandelActiveTestAppointmentConstraint();
            _HandelAppointmentLockedConstraint();
        }

        private void _FillDataToLabels()
        {
            lblDLAppID.Text = _LoaclDrivingLicenseApplication.LocalDrivingLicenseApplicationID.ToString();
            // تصحيح الخطأ في جلب اسم الفئة
            lblDClass.Text = _LoaclDrivingLicenseApplication.LicenseClassInfo.ClassName;
            lblName.Text = _LoaclDrivingLicenseApplication.PersonInfo.FirstName + " " + _LoaclDrivingLicenseApplication.PersonInfo.LastName;
            lblTrail.Text = _LoaclDrivingLicenseApplication.TotalTrialsPerTest((int)_TestTypeID).ToString();

            // التأكد من عرض التاريخ والرسوم حتى لا تظهر علامات استفهام
            lblDate.Text = (_Mode == enMode.AddNew) ? DateTime.Now.ToShortDateString() : _TestAppointment.AppointmentDate.ToShortDateString();

            if (_Mode == enMode.AddNew)
                lblFees.Text = clsTestTypes.Find((int)_TestTypeID).TestTypeFees.ToString();
            else
                lblFees.Text = _TestAppointment.PaidFees.ToString();
        }
    }
}
