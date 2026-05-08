using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DVDLDataAccessLayer
{
    public class clsTestData
    {
        static public bool GetTestInfoByID(int TestID, ref int TestAppointmentID, ref bool TestResult
            , ref string Notes, ref int CreatedByUserID)
        {
            bool IsFound = false;
            SqlConnection connection = new SqlConnection(clsConnectionSetting.ConnectionString);
            string query = @"select * from Tests where TestID = @TestID";
            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@TestID", TestID);
            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();
                if (reader.Read())
                {
                    IsFound = true;
                    TestAppointmentID = (int)reader["TestAppointmentID"];
                    TestResult = (bool)reader["TestResult"];
                    Notes = (string)reader["Notes"];
                    CreatedByUserID = (int)reader["CreatedByUserID"];
                }
                reader.Close();
            }
            catch { IsFound = false; }
            finally
            { 
                connection.Close();
            }
            return IsFound;
        }
        public static bool GetLastTestByPersonAndTestTypeAndLicenseClass
    (int PersonID, int LicenseClassID, int TestTypeID, ref int TestID,
     ref int TestAppointmentID, ref bool TestResult, ref string Notes, ref int CreatedByUserID)
        {
            bool isFound = false;

            SqlConnection connection = new SqlConnection(clsConnectionSetting.ConnectionString);

            string query = @"SELECT TOP 1 Tests.TestID, Tests.TestAppointmentID, Tests.TestResult, 
                    Tests.Notes, Tests.CreatedByUserID
                    FROM LocalDrivingLicenseApplications 
                    INNER JOIN Tests ON LocalDrivingLicenseApplications.LocalDrivingLicenseApplicationID = Tests.TestAppointmentID 
                    INNER JOIN TestAppointments ON Tests.TestAppointmentID = TestAppointments.TestAppointmentID 
                    INNER JOIN Applications ON LocalDrivingLicenseApplications.ApplicationID = Applications.ApplicationID
                    WHERE (Applications.ApplicantPersonID = @PersonID) 
                    AND (LocalDrivingLicenseApplications.LicenseClassID = @LicenseClassID)
                    AND (TestAppointments.TestTypeID = @TestTypeID)
                    ORDER BY Tests.TestAppointmentID DESC";

            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@PersonID", PersonID);
            command.Parameters.AddWithValue("@LicenseClassID", LicenseClassID);
            command.Parameters.AddWithValue("@TestTypeID", TestTypeID);

            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();

                if (reader.Read())
                {
                    isFound = true;
                    TestID = (int)reader["TestID"];
                    TestAppointmentID = (int)reader["TestAppointmentID"];
                    TestResult = (bool)reader["TestResult"];
                    Notes = (reader["Notes"] == DBNull.Value) ? "" : (string)reader["Notes"];
                    CreatedByUserID = (int)reader["CreatedByUserID"];
                }
                reader.Close();
            }
            catch { isFound = false; }
            finally 
            { 
                connection.Close(); 
            }

            return isFound;
        }
        static public DataTable GetAllTests()
        {
            DataTable dt = new DataTable();
            SqlConnection connection = new SqlConnection(clsConnectionSetting.ConnectionString);
            string query = "select * from Tests order by TestID";
            SqlCommand command = new SqlCommand(query, connection);
            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();
                if (reader.HasRows)
                dt.Load(reader);

                reader.Close();
            }
            catch { }
            finally
            {
                connection.Close();
            }
            return dt;
        }
        static public int AddNewTest(int TestAppointmentID, bool TestResult
            , string Notes, int CreatedByUserID)
        {
            int TestID = -1;
            SqlConnection connection = new SqlConnection(clsConnectionSetting.ConnectionString);
            string query = @"INSERT INTO Tests (TestAppointmentID, TestResult, Notes, CreatedByUserID)
                             VALUES
                             (@TestAppointmentID, @TestResult, @Notes, @CreatedByUserID)
                             UPDATE TestAppointments
                             SET IsLocked = 1 WHERE TestAppointmentID = @TestAppointmentID
                             SELECT SCOPE_IDENTITY();";
            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@TestAppointmentID", TestAppointmentID);
            command.Parameters.AddWithValue ("@TestResult", TestResult);
            if (string.IsNullOrEmpty(Notes))
                command.Parameters.AddWithValue("@Notes", System.DBNull.Value);
            else
                command.Parameters.AddWithValue("@Notes", Notes);
            command.Parameters.AddWithValue("@CreatedByUserID", CreatedByUserID);
            try
            {
                connection.Open();
                object result = command.ExecuteScalar();
                if (result != null && int.TryParse(result.ToString(), out int ID))
                    TestID = ID;
                else
                    TestID = -1;
            }
            catch { }
            finally 
            {
                connection.Close(); 
            }
            return TestID;
        }
        static public bool UpdateTest(int TestID, int TestAppointmentID, bool TestResult
            , string Notes, int CreatedByUserID)
        {
            int RowAffected = 0;
            SqlConnection connection = new SqlConnection(clsConnectionSetting.ConnectionString);
            string query = @"UPDATE Tests
                            SET 
                            TestAppointmentID = @TestAppointmentID, 
                            TestResult = @TestResult, 
                            Notes = @Notes, 
                            CreatedByUserID = @CreatedByUserID
                            WHERE TestID = @TestID";
            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@TestID", TestID);
            command.Parameters.AddWithValue("@TestAppointmentID", TestAppointmentID);
            command.Parameters.AddWithValue("@TestResult", TestResult);
            if (string.IsNullOrEmpty(Notes))
                command.Parameters.AddWithValue("@Notes", System.DBNull.Value);
            else
                command.Parameters.AddWithValue("@Notes", Notes);
            command.Parameters.AddWithValue("@CreatedByUserID", CreatedByUserID);
            try
            {
                connection.Open();
                RowAffected = command.ExecuteNonQuery();
                if (RowAffected > 0)
                    return true;
                else
                    return false;
            }
            catch { }
            finally
            {
                connection.Close(); 
            }
            return false;
        }
        public static byte GetPassedTestCount(int LocalDrivingLicenseApplicationID)
        {
            byte PassedTestCount = 0;

            SqlConnection connection = new SqlConnection(clsConnectionSetting.ConnectionString);

            string query = @"SELECT PassedTestCount = count(TestTypeID)
                     FROM Tests INNER JOIN
                     TestAppointments ON Tests.TestAppointmentID = TestAppointments.TestAppointmentID
                     WHERE (TestAppointments.LocalDrivingLicenseApplicationID = @LocalDrivingLicenseApplicationID) 
                     AND (Tests.TestResult = 1)";

            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@LocalDrivingLicenseApplicationID", LocalDrivingLicenseApplicationID);

            try
            {
                connection.Open();

                object result = command.ExecuteScalar();

                if (result != null && byte.TryParse(result.ToString(), out byte count))
                {
                    PassedTestCount = count;
                }
            }
            catch { }
            finally
            {
                connection.Close();
            }

            return PassedTestCount;
        }
    }
}
