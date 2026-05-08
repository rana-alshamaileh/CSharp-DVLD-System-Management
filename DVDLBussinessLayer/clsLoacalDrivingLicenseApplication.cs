using DVDLDataAccessLayer;
using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics.Eventing.Reader;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace DVDLBussinessLayer
{
    public  class clsLoacalDrivingLicenseApplication : clsApplication
    {
    
            public enum enMode { AddNew = 0, Update = 1 }
            public enMode Mode = enMode.AddNew;

            public int LocalDrivingLicenseApplicationID { get; set; }
            public int LicenseClassID { get; set; }
           public clsLicenceClass LicenseClassInfo;
            public clsLoacalDrivingLicenseApplication()
            {
                this.LocalDrivingLicenseApplicationID = -1;
                this.LicenseClassID = -1;
                Mode = enMode.AddNew;
            }
            private clsLoacalDrivingLicenseApplication(int LocalDrivingLicenseApplicationID, int ApplicationID,
                int ApplicantPersonID, DateTime ApplicationDate, int ApplicationTypeID,
                enStatus ApplicationStatus, DateTime LastStatusDate, decimal PaidFees, int CreatedByUserID,
                int LicenseClassID)

                : base(ApplicationID, ApplicantPersonID, ApplicationDate, ApplicationTypeID,
                       ApplicationStatus, LastStatusDate, PaidFees, CreatedByUserID)
            {
                this.LocalDrivingLicenseApplicationID = LocalDrivingLicenseApplicationID;
                this.LicenseClassID = LicenseClassID;
                this.LicenseClassInfo = clsLicenceClass.Find(LicenseClassID);
                this.Mode = enMode.Update;
            }

            public static new clsLoacalDrivingLicenseApplication FindByLocalDrivingLicenseAppID(int LocalDrivingLicenseApplicationID)
            {
                int ApplicationID = -1, LicenseClassID = -1;

                if (clsLoacalDrivingLicenseApplicationData.GetLoacalDrivingLicenseApplicationDataByID(
                    LocalDrivingLicenseApplicationID, ref ApplicationID, ref LicenseClassID))
                {
                    clsApplication Application = clsApplication.FindBaseApplication(ApplicationID);

                    return new clsLoacalDrivingLicenseApplication(
                        LocalDrivingLicenseApplicationID, Application.ApplicationID,
                        Application.ApplicantPersonID, Application.ApplicationDate,
                        Application.ApplicationTypeID, Application.ApplicationStatus,
                        Application.LastStatusDate, Application.PaidFees, Application.CreatedByUserID,
                        LicenseClassID);
                }
                else
                    return null;
            }

            public new bool Save()
            {
                base.Mode = (clsApplication.enMode)this.Mode;
                if (!base.Save())
                    return false;

                switch (Mode)
                {
                    case enMode.AddNew:
                        if (_AddLocalDrivingLicenseApplication())
                        {
                            Mode = enMode.Update;
                            return true;
                        }
                        return false;

                    case enMode.Update:
                        return _UpdateLocalDrivingLicenseApplication();
                }
                return false;
            }

            private bool _AddLocalDrivingLicenseApplication()
            {
                this.LocalDrivingLicenseApplicationID = clsLoacalDrivingLicenseApplicationData.AddLoacalDrivingLicenseApplication(
                    this.ApplicationID, this.LicenseClassID);

                return (this.LocalDrivingLicenseApplicationID != -1);
            }

            private bool _UpdateLocalDrivingLicenseApplication()
            {
                return clsLoacalDrivingLicenseApplicationData.UpdateLoacalDrivingLicenseApplication(
                    this.LocalDrivingLicenseApplicationID, this.ApplicationID, this.LicenseClassID);
            }


            public static bool DoesPassTestType(int LocalDrivingLicenseApplicationID, int TestTypeID)
            {
                return clsLoacalDrivingLicenseApplicationData.DoesPassTestType(LocalDrivingLicenseApplicationID, TestTypeID);
            }

            public static bool DoesAttendTestType(int LocalDrivingLicenseApplicationID, int TestTypeID)
            {
                return clsLoacalDrivingLicenseApplicationData.DoesAttendTestType(LocalDrivingLicenseApplicationID, TestTypeID);
            }
            public bool DoesAttendTestType(int TestTypeID)
            {
                return clsLoacalDrivingLicenseApplicationData.DoesAttendTestType(this.LocalDrivingLicenseApplicationID, TestTypeID);
            }

            public byte TotalTrialsPerTest(int TestTypeID)
            {
                return clsLoacalDrivingLicenseApplicationData.TotalTrialsPerTest(this.LocalDrivingLicenseApplicationID, TestTypeID);
            }
        public byte TotalTrialsPerTest(int LocalDrivingLicenseApplicationID, int TestTypeID)
        {
            return clsLoacalDrivingLicenseApplicationData.TotalTrialsPerTest(LocalDrivingLicenseApplicationID, TestTypeID);
        }
        public bool AttendTest(int LocalDrivingLicenseApplicationID, int TestTypeID)
        {
            return clsLoacalDrivingLicenseApplicationData.TotalTrialsPerTest(LocalDrivingLicenseApplicationID, TestTypeID) > 0;
        }
        public bool AttendTest( int TestTypeID)
        {
            return clsLoacalDrivingLicenseApplicationData.TotalTrialsPerTest(this.LocalDrivingLicenseApplicationID, TestTypeID) > 0;
        }

        public static bool IsThereAnActiveScheduledTest(int LocalDrivingLicenseApplicationID, int TestTypeID)
            {
                return clsLoacalDrivingLicenseApplicationData.IsThereAnActiveScheduledTest(LocalDrivingLicenseApplicationID, TestTypeID);
            }
             public bool IsThereAnActiveScheduledTest(int TestTypeID)
             {
                 return clsLoacalDrivingLicenseApplicationData.IsThereAnActiveScheduledTest(this.LocalDrivingLicenseApplicationID, TestTypeID);
             }

             public static DataTable GetAllLocalDrivingLicenseApplications()
             {
                 return clsLoacalDrivingLicenseApplicationData.GetAllLoacalDrivingLicenseApplicationDataByApplications();
             }
             public static bool DeleteLocalDrivingLicenseApplication(int LocalDrivingLicenseApplicationID)
             {
                 return clsLoacalDrivingLicenseApplicationData.DeleteLoacalDrivingLicenseApplication(LocalDrivingLicenseApplicationID);
             }
             public bool DoesPassTestType(int TestTypeID)
             {
                 return clsLoacalDrivingLicenseApplicationData.DoesPassTestType(this.LocalDrivingLicenseApplicationID, TestTypeID);
             }
        public clsTest GetLastTestPerTestType(int TestTypeID)
        {
            return clsTest.FindLastTestPerPersonAndTestTypeAndLicenseClass(this.ApplicantPersonID, LicenseClassID, (clsTestTypes.enTestType)TestTypeID);
        }
        public byte GetPassedTestPerType()
        {
            return clsTest.GetPassedTestCount(this.LocalDrivingLicenseApplicationID);
        }
        static public byte GetPassedTestPerType(int LocalDrivingLicenseApplicationID)
        {
            return clsTest.GetPassedTestCount(LocalDrivingLicenseApplicationID);
        }
        public bool PassedAllTest()
        {
            return  clsTest.PassedAllTest(this.LocalDrivingLicenseApplicationID);
        }
       static public bool PassedAllTest(int LocalDrivingLicenseApplicationID)
        {
            return clsTest.PassedAllTest(LocalDrivingLicenseApplicationID);
        }
        public int IssueLicenseForTheFirstTime(string Notes, int CreatedByUserID)
        {
            int DriverID = -1;
            clsDriver driver = clsDriver.FindByPersonID(this.ApplicantPersonID);
            if(driver == null)
            {
                // we check if the driver already there for this person
                driver = new clsDriver();
                driver.PersonID = this.ApplicantPersonID;
                driver.CreatedByUserID = CreatedByUserID;
                if (driver.Save())
                {
                    DriverID = driver.DriverID;
                }
                else
                {
                    return -1;
                }
            }
            else
            {
                DriverID = driver.DriverID;
            }
            // driver is there , so we add new license
            clsLicense license = new clsLicense();
            license.ApplicationID = this.ApplicationID;
            license.DriverID = DriverID;
            license.LicenseClass = this.LicenseClassID;
            license.IssueDate = DateTime.Now;
            license.ExpirationDate = DateTime.Now.AddYears(this.LicenseClassInfo.DefaultValidityLength);
            license.Notes = Notes;
            license.PaidFees =(float)this.LicenseClassInfo.ClassFees;
            license.IsActive = true;
            license.IssueReason = clsLicense.enIssueReason.FirstTime;
            license.CreatedByUserID = CreatedByUserID;
            if (license.Save())
            {
                SetComplete();
                return license.LicenseID;
            }
            else
                return -1;      
        }
        public bool SetComplete()
        {
            return clsApplicationData.UpdateStatus(this.ApplicationID, 3);
        }
        public bool IsLicenseIssued()
        {
            return (GetActiveLicenseID() != -1);
        }
        public int GetActiveLicenseID()
        {
            return clsLicense.GetActiveLicenseIDByPersonID(this.ApplicantPersonID, this.LicenseClassID);
        }
    }
    }

