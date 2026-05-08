using DVDLDataAccessLayer;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace DVDLBussinessLayer
{
    public class clsTestTypes
    {
        public int TestTypeID {  get; set; }
        public string TestTypeTitle { get; set; }
        public string TestTypeDescription { get; set; }
        public decimal TestTypeFees { get; set; }
        public enum enTestType { Vision = 1, Written = 2 , Street = 3};
        clsTestTypes(int  testTypeID, string testTypeTitle, string testTypeDescription, decimal testTypeFees)
        {
            TestTypeID = testTypeID;
            TestTypeTitle = testTypeTitle;
            TestTypeDescription = testTypeDescription;
            TestTypeFees = testTypeFees;
        }
        static public DataTable GetAllTestTypes()
        {
            return clsTestTypesData.GetAllTestTypes();
        }
        public bool Save()
        {
            return clsTestTypesData.UpdateTestTypes(TestTypeID, TestTypeTitle, TestTypeDescription, TestTypeFees);
        }
        static public clsTestTypes Find(int testTypeID)
        {
            string TestTypeTitle = "";  
            string TestTypeDescription = "";
            decimal TestTypeFees = 0;
            if (clsTestTypesData.Find(testTypeID, ref TestTypeTitle, ref TestTypeDescription, ref TestTypeFees))
                return new clsTestTypes(testTypeID, TestTypeTitle, TestTypeDescription, TestTypeFees);
            else
                return null;
        }
    }
}
