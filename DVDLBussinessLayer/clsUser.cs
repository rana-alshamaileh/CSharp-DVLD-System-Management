using DVDLDataAccessLayer;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DVDLBussinessLayer
{
   public class clsUser
   {
        public int UserID { get; set; }
        public string UserName { get; set; }
        public string Password { get; set; }
        public int PersonID { get; set; }
        public bool IsActive { get; set; }
        public clsPerson PersonInfo;
        enum enMode { AddUser =  0, UpdateUser = 1 }
        enMode UserMode;
        public clsUser()
        {
            this.UserName = "";
            this.Password = "";
            this.IsActive = true;
            UserMode = enMode.AddUser;
        }
        clsUser(int userID, string userName, bool isActive)
        {
            UserID = userID;
            UserName = userName;
            IsActive = isActive;
            UserMode = enMode.UpdateUser;
        }
        private clsUser(int UserID, int PersonID, string UserName, string Password, bool IsActive)
        {
            this.UserID = UserID;
            this.PersonID = PersonID;
            PersonInfo = clsPerson.FindPerson(PersonID);
            this.UserName = UserName;
            this.Password = Password;
            this.IsActive = IsActive;
            this.UserMode = enMode.UpdateUser;
        }

        static public DataTable GetAllUsers()
        {
            return clsUserData.GetAllUsers();
        }
        private bool _AddNewUser()
        {
            this.UserID = clsUserData.AddNewUser(this.PersonID, this.UserName, this.Password, this.IsActive);
            return (this.UserID != -1);
        }

        private bool _UpdateUser()
        {
            return clsUserData.UpdateUser(this.UserID, this.PersonID, this.UserName, this.Password, this.IsActive);
        }
        public bool Save()
        {
            switch (UserMode)
            {
                case enMode.AddUser:
                    if(_AddNewUser())
                    {
                        UserMode = enMode.UpdateUser;
                        return true;
                    }
                    else
                        return false;
                    case enMode.UpdateUser:
                    return _UpdateUser();
            }
            return false;
        }
        static public clsUser FindUser(int userID)
        {
            string userName = "", Password = "";
            int personID = -1;
            bool isActive = false;

            if (clsUserData.FindUser(ref userID, ref personID, ref userName, ref isActive))
                return new clsUser(userID, personID, userName, Password, isActive);
            else
                return null;
        }
        public static clsUser FindByUserID(int UserID)
        {
            int PersonID = -1;
            string UserName = "", Password = "";
            bool IsActive = false;

            if (clsUserData.GetUserByUserID(UserID, ref PersonID, ref UserName, ref Password, ref IsActive))
            {
                return new clsUser(UserID, PersonID, UserName, Password, IsActive);
            }
            else
            {
                return null;
            }
        }

        public static clsUser FindByPersonID(int PersonID)
        {
            int UserID = -1;
            string UserName = "", Password = "";
            bool IsActive = false;

            if (clsUserData.GetUserByPersonID(PersonID, ref UserID, ref UserName, ref Password, ref IsActive))
            {
                return new clsUser(UserID, PersonID, UserName, Password, IsActive);
            }
            else
            {
                return null;
            }
        }

        public static clsUser FindByUserNameAndPassword(string UserName, string Password)
        {
            int UserID = -1, PersonID = -1;
            bool IsActive = false;

            if (clsUserData.GetUserByUserNameAndPassword(UserName, Password, ref UserID, ref PersonID, ref IsActive))
            {
                return new clsUser(UserID, PersonID, UserName, Password, IsActive);
            }
            else
            {
                return null;
            }
        }
        static public bool DeleteUser(int UserID)
        {
            return clsUserData.DeleteUser(UserID);
        }
        static public bool IsUserExist(int UserID)
        {
            return clsUserData.IsUserExist(UserID);
        }
        static public bool IsUserExist(string UserName)
        {
            return clsUserData.IsUserExist(UserName);
        }

        public bool ChangePassword(string NewPassword)
{
    return clsUserData.ChangePassword(this.UserID, NewPassword);
}

public static bool ChangePassword(int UserID, string NewPassword)
{
    return clsUserData.ChangePassword(UserID, NewPassword);
}




        public static bool IsUserExistForPersonID(int PersonID)
        {
            return clsUserData.IsUserExistForPersonID(PersonID);
        }
    }
}
