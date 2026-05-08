using DVDLDataAccessLayer;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Net;
using System.Security.Policy;
using System.Text;
using System.Threading.Tasks;

namespace DVDLBussinessLayer
{
    public class clsPerson
    {
        public int PersonID { get; set; }
        public string NationalNo { get; set; }
        public string FirstName { get; set; }
        public string SecondName { get; set; }
        public string ThirdName { get; set; }
        public string LastName { get; set; }
        public DateTime DateOfBirth { get; set; }
        public string Phone { get; set; }
        public string Email { get; set; }
        public byte Gendor { get; set; }
        public string Address { get; set; }
        public int NationalityCountryID { get; set; }
        public string ImagePath { get; set; }


        enum enPersonMode { AddPerson = 0, UpdatePerson = 1 }
        enPersonMode PersonMode;
        public clsPerson()
        {
            this.PersonID = -1;
            this.NationalNo = "";
            this.FirstName = "";
            this.SecondName = "";
            this.ThirdName = "";
            this.LastName = "";
            this.DateOfBirth = DateTime.Now;
            this.Phone = "";
            this.Email = "";
            this.Gendor = 0;
            this.Address = "";
            this.NationalityCountryID = -1;
            this.ImagePath = "";
            PersonMode = enPersonMode.AddPerson;
        }
        clsPerson(int personID, string nationalNo, string firstName, string secondName, string thirdName, string lastName, DateTime dateOfBirth
            , string phone, string email, byte gendor, string address, int nationalityCountryID, string imagePath)
        {
            PersonID = personID;
            NationalNo = nationalNo;
            FirstName = firstName;
            SecondName = secondName;
            ThirdName = thirdName;
            LastName = lastName;
            DateOfBirth = dateOfBirth;
            Phone = phone;
            Email = email;
            Gendor = gendor;
            Address = address;
            NationalityCountryID = nationalityCountryID;
            ImagePath = imagePath;
            PersonMode = enPersonMode.UpdatePerson;
        }

        static public DataTable GetAllPeople()
        {
            return clsPersonData.GetAllPeople();
        }
        private bool _AddNewPerson()
        {
            this.PersonID = clsPersonData.AddNewPerson(NationalNo, FirstName, SecondName, ThirdName, LastName, DateOfBirth, Gendor,
                Address, Phone, Email, NationalityCountryID, ImagePath);
            return (this.PersonID != -1);
        }
        private bool _UpdaetPerson()
        {
            return clsPersonData.UpdatePerson(PersonID, NationalNo, FirstName, SecondName, ThirdName, LastName, DateOfBirth, Gendor, Address,
                Phone, Email, NationalityCountryID, ImagePath);
        }
        public bool Save()
        {
            switch (PersonMode)
            {
                case enPersonMode.AddPerson:
                    if (_AddNewPerson())
                    {
                        PersonMode = enPersonMode.UpdatePerson;
                        return true;
                    }
                    else
                        return false;
                case enPersonMode.UpdatePerson:
                    return _UpdaetPerson();
            }
            return false;
        }
        static public clsPerson FindPerson(int PersonID)
        {
            string NationalNo = "", FirstName = "", SecondName = "", ThirdName = "", LastName = "", Address = "", Email = "", Phone = "", ImagePath = "";
            int NationalityCountryID = -1;byte Gendor = 0;
            DateTime DateOfBirth = DateTime.Now;
            if (clsPersonData.FindPerson(ref PersonID, ref NationalNo, ref FirstName, ref SecondName, ref ThirdName,
                ref LastName, ref DateOfBirth, ref Gendor, ref Address, ref Phone, ref Email, ref NationalityCountryID, ref ImagePath))
            {
                return new clsPerson(PersonID, NationalNo, FirstName, SecondName, ThirdName, LastName, DateOfBirth, Phone, Email, Gendor,
                    Address, NationalityCountryID, ImagePath);
            }
            else
                return null;
        }
        static public clsPerson FindPerson(string NationalNo) 
        {
            int PersonID = -1; 
            string FirstName = "", SecondName = "", ThirdName = "", LastName = "";
            string Address = "", Email = "", Phone = "", ImagePath = "";
            int NationalityCountryID = -1;
            byte Gendor = 0;
            DateTime DateOfBirth = DateTime.Now;

            if (clsPersonData.FindPerson( ref NationalNo,ref PersonID, ref FirstName, ref SecondName, ref ThirdName,
                ref LastName, ref DateOfBirth, ref Gendor, ref Address, ref Phone, ref Email, ref NationalityCountryID, ref ImagePath))
            {
                return new clsPerson(PersonID, NationalNo, FirstName, SecondName, ThirdName, LastName, DateOfBirth, Phone, Email, Gendor,
                    Address, NationalityCountryID, ImagePath);
            }
            else
                return null;
        }
        static public bool DeletePerson(int PersonID)
        {
            return clsPersonData.DeletePerson(PersonID);
        }
        static public bool IsPersonExist(string NationalNo)
        {
            return clsPersonData.IsPersonExist(NationalNo);
        }
        static public bool IsPersonExist(int PersonId)
        {
            return clsPersonData.IsPersonExist(PersonId);
        }
    }
    }             