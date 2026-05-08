using DVDLDataAccessLayer;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DVDLBussinessLayer
{
    public class clsDriver
    {
        public int DriverID { get; set; }
        public int PersonID { get; set; }
        public int CreatedByUserID {  get; set; }
        public DateTime CreatedDate { get; set; }
        public clsPerson personInfo;
        public enum enMode { AddNew =  0, Update = 1 }
        public enMode Mode = enMode.AddNew;
       public clsDriver()
        {
            DriverID = 0;
            PersonID = 0;
            CreatedByUserID = 0;
            CreatedDate = DateTime.Now;
            Mode = enMode.AddNew;
        }
        clsDriver(int driverID, int personID, int createdByUserID, DateTime createdDate)
        {
            DriverID = driverID;
            PersonID = personID;
            CreatedByUserID = createdByUserID;
            CreatedDate = createdDate;
            personInfo = clsPerson.FindPerson(personID);
            Mode = enMode.Update;
        }
        static public clsDriver FindByDriverID(int driverID)
        {
            int  personID = -1, createdByUserID = -1;
            DateTime createdDate = DateTime.Now;
            if (clsDriversData.GetDriversInfoByDriverID(driverID, ref personID, ref createdByUserID, ref createdDate))
            {
               return new clsDriver(driverID, personID, createdByUserID, createdDate);
            }
            return null;
        }
        static public clsDriver FindByPersonID(int personID)
        {
            int driverID = -1, createdByUserID = -1;
            DateTime createdDate = DateTime.Now;
            if (clsDriversData.GetDriversInfoByPersonID(personID, ref driverID, ref createdByUserID, ref createdDate))
            {
                return new clsDriver(driverID, personID, createdByUserID, createdDate);
            }
            return null;
        }
        static public DataTable GetAllDrivers()
        {
            return clsDriversData.GetAllDrivers();
        }
        bool _AddNewDriver()
        {
            this.DriverID = clsDriversData.AddNewDriver(PersonID, CreatedByUserID);
            return (this.DriverID != -1);
        }
        bool _UpdateDriver()
        {
            return clsDriversData.UpdateDriver(DriverID, PersonID, CreatedByUserID, CreatedDate);
        }
        public bool Save()
        {
            switch(Mode)
            {
                case enMode.AddNew:
                    if(_AddNewDriver())
                    {
                        Mode = enMode.Update;
                        return true;
                    }
                    return false;
                    case enMode.Update:
                    return _UpdateDriver();
            }
            return false;
        }
        public static DataTable GetLicenses(int DriverID)
        {
            return clsDriversData.GetLicenses(DriverID);
        }
    }
}
