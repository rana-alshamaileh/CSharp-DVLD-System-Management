using DVDLDataAccessLayer;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DVDLBussinessLayer
{
    public class clsLicenceClass
    {
       
            public int LicenseClassID { get; set; }
            public string ClassName { get; set; }
            public string ClassDescription { get; set; }
            public byte MinimumAllowedAge { get; set; }
            public byte DefaultValidityLength { get; set; }
            public decimal ClassFees { get; set; }
            public enum enMode { AddNew =  0, Update = 1 }
            public enMode Mode = enMode.AddNew;
        
            public clsLicenceClass(int LicenseClassID, string ClassName, string ClassDescription,
                byte MinimumAllowedAge, byte DefaultValidityLength, decimal ClassFees)
            {
                this.LicenseClassID = LicenseClassID;
                this.ClassName = ClassName;
                this.ClassDescription = ClassDescription;
                this.MinimumAllowedAge = MinimumAllowedAge;
                this.DefaultValidityLength = DefaultValidityLength;
                this.ClassFees = ClassFees;
                Mode = enMode.Update;
            }

            public static clsLicenceClass Find(int LicenseClassID)
            {
                string ClassName = "", ClassDescription = "";
                byte MinimumAllowedAge = 18, DefaultValidityLength = 10;
                decimal ClassFees = 0;

                if (clsLicenceClassData.GetLicenseClassInfoByID(LicenseClassID, ref ClassName,
                    ref ClassDescription, ref MinimumAllowedAge, ref DefaultValidityLength, ref ClassFees))

                    return new clsLicenceClass(LicenseClassID, ClassName, ClassDescription,
                        MinimumAllowedAge, DefaultValidityLength, ClassFees);
                else
                    return null;
            }

            public static clsLicenceClass Find(string ClassName)
            {
                int LicenseClassID = -1;
                string ClassDescription = "";
                byte MinimumAllowedAge = 18, DefaultValidityLength = 10;
                decimal ClassFees = 0;

                if (clsLicenceClassData.GetLicenseClassInfoByClassName(ClassName, ref LicenseClassID,
                    ref ClassDescription, ref MinimumAllowedAge, ref DefaultValidityLength, ref ClassFees))

                    return new clsLicenceClass(LicenseClassID, ClassName, ClassDescription,
                        MinimumAllowedAge, DefaultValidityLength, ClassFees);
                else
                    return null;
            }
        
        static public DataTable GetAllLicenceClass()
        {
            return clsLicenceClassData.GetAllLicenceClass();
        }
    }
}
