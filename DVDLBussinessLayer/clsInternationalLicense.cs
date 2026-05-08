using DVDLDataAccessLayer;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DVDLBussinessLayer
{
    public class clsInternationalLicense : clsApplication
    {
   
         
            public new enum enMode { AddNew = 0, Update = 1 };
            public new enMode Mode = enMode.AddNew;

            public int InternationalLicenseID { get; set; }
            public int DriverID { get; set; }
        public clsDriver DriverInfo { get; set; }
            public int IssuedUsingLocalLicenseID { get; set; }
            public DateTime IssueDate { get; set; } 
            public DateTime ExpirationDate { get; set; }
            public bool IsActive { get; set; }

            public clsInternationalLicense()
            {
            this.ApplicationTypeID = (int)clsApplication.enApplicationType.NewInternationalLicense;

            this.InternationalLicenseID = -1;
                this.DriverID = -1;
                this.IssuedUsingLocalLicenseID = -1;
                this.IssueDate = DateTime.Now;
                this.ExpirationDate = DateTime.Now.AddYears(1);
                this.IsActive = true;

                Mode = enMode.AddNew;
            }

            private clsInternationalLicense(int InternationalLicenseID, int ApplicationID,
                int ApplicantPersonID, DateTime ApplicationDate, enStatus ApplicationStatus,
                DateTime LastStatusDate, float PaidFees, int CreatedByUserID,
                int DriverID, int IssuedUsingLocalLicenseID, DateTime IssueDate,
                DateTime ExpirationDate, bool IsActive)
            {
                base.ApplicationID = ApplicationID;
                base.ApplicantPersonID = ApplicantPersonID;
                base.ApplicationDate = ApplicationDate;
            base.ApplicationTypeID = (int)clsApplication.enApplicationType.NewInternationalLicense;
                base.ApplicationStatus = ApplicationStatus; 
                base.LastStatusDate = LastStatusDate;
                base.PaidFees = (decimal)PaidFees;
                base.CreatedByUserID = CreatedByUserID;

                this.InternationalLicenseID = InternationalLicenseID;
                this.DriverID = DriverID;
                this.IssuedUsingLocalLicenseID = IssuedUsingLocalLicenseID;
                this.IssueDate = IssueDate;
                this.ExpirationDate = ExpirationDate;
                this.IsActive = IsActive;
                this.DriverInfo = clsDriver.FindByDriverID(DriverID);
                Mode = enMode.Update;
            }

            public static new clsInternationalLicense Find(int InternationalLicenseID)
            {
                int ApplicationID = -1, DriverID = -1, IssuedUsingLocalLicenseID = -1, CreatedByUserID = -1;
                DateTime IssueDate = DateTime.Now, ExpirationDate = DateTime.Now;
                bool IsActive = true;

                if (clsInternationalLicenseData.GetInternationalLicenseByID(InternationalLicenseID,
                    ref ApplicationID, ref DriverID, ref IssuedUsingLocalLicenseID,
                    ref IssueDate, ref ExpirationDate, ref IsActive, ref CreatedByUserID))
                {
                    // نستخدم Find الخاص بالأب لجلب البيانات المشتركة
                    clsApplication Application = clsApplication.FindBaseApplication(ApplicationID);

                    return new clsInternationalLicense(InternationalLicenseID, Application.ApplicationID,
                        Application.ApplicantPersonID, Application.ApplicationDate,
                        (enStatus)Application.ApplicationStatus, Application.LastStatusDate,
                        (float)Application.PaidFees, Application.CreatedByUserID,
                        DriverID, IssuedUsingLocalLicenseID, IssueDate, ExpirationDate, IsActive);
                }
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
                        if (AddNewInternationalLicense())
                        {
                            Mode = enMode.Update;
                            return true;
                        }
                        return false;

                    case enMode.Update:
                        return _UpdateInternationalLicense();
                }
                return false;
            }

            public bool AddNewInternationalLicense()
            {
                this.InternationalLicenseID = clsInternationalLicenseData.AddNewInternationalLicense(
                    this.ApplicationID, this.DriverID, this.IssuedUsingLocalLicenseID,
                    this.IssueDate, this.ExpirationDate, this.IsActive, this.CreatedByUserID);

                return (this.InternationalLicenseID != -1);
            }

            private bool _UpdateInternationalLicense()
            {
                return clsInternationalLicenseData.UpdateInternationalLicense(
                    this.InternationalLicenseID, this.ApplicationID, this.DriverID,
                    this.IssuedUsingLocalLicenseID, this.IssueDate, this.ExpirationDate,
                    this.IsActive, this.CreatedByUserID);
            }
        public static DataTable GetInternationalLicenses(int DriverID)
        {
            return clsInternationalLicenseData.GetInternationalLicenses(DriverID);
        }
        public static int GetActiveInternationalLicenseIDByDriverID(int DriverID)
        {
            return clsInternationalLicenseData.GetActiveInternationalLicenseIDByDriverID(DriverID);
        }
        public static DataTable GetAllInternationalLicenses()
        {
            return clsInternationalLicenseData.GetAllInternationalLicenses();
        }
    }
    }



