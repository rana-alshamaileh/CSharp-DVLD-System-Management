using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DVDLDataAccessLayer
{
    public class clsLoacalDrivingLicenseApplicationData
    {
        static public bool GetLoacalDrivingLicenseApplicationDataByID(int LocalDrivingLicenseApplicationID, ref int ApplicationID, ref int LicenseClassID)
        {
            bool IsFound = false;
            SqlConnection connection = new SqlConnection(clsConnectionSetting.ConnectionString);
            string query = @"SELECT * FROM LocalDrivingLicenseApplications
                            WHERE LocalDrivingLicenseApplicationID = @LocalDrivingLicenseApplicationID";
            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@LocalDrivingLicenseApplicationID", LocalDrivingLicenseApplicationID);
            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();
                if ( reader.Read())
                {
                    IsFound = true;
                    ApplicationID = (int)reader["ApplicationID"];
                    LicenseClassID = (int)reader["LicenseClassID"];
                }
                else
                    IsFound = false;
                reader.Close();
            }
            catch { IsFound = false; }
            finally
            {
                connection.Close();
            }
            return IsFound;
        }
        static public bool GetLoacalDrivingLicenseApplicationDataByApplicationID( int ApplicationID,ref int LocalDrivingLicenseApplicationID , ref int LicenseClassID)
        {
            bool IsFound = false;
            SqlConnection connection = new SqlConnection(clsConnectionSetting.ConnectionString);
            string query = @"SELECT * FROM LocalDrivingLicenseApplications
                            WHERE ApplicationID = @ApplicationID";
            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@ApplicationID", ApplicationID);
            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();
                if (reader.Read())
                {
                    IsFound = true;
                    LocalDrivingLicenseApplicationID = (int)reader["LocalDrivingLicenseApplicationID"];
                    LicenseClassID = (int)reader["LicenseClassID"];
                }
                else
                    IsFound = false;
            }
            catch { IsFound = false; }
            finally
            {
                connection.Close();
            }
            return IsFound;
        }
        static public DataTable GetAllLoacalDrivingLicenseApplicationDataByApplications()
        {
            DataTable dataTable = new DataTable();
            SqlConnection connection = new SqlConnection(clsConnectionSetting.ConnectionString);
            string query = @"SELECT * FROM LocalDrivingLicenseApplications_View
                             ORDER BY ApplicationDate desc";
            SqlCommand command = new SqlCommand(query, connection);
            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();
                if (reader.HasRows)
                    dataTable.Load(reader);
                reader.Close();
            }
            catch { }
            finally
            {
                connection.Close();
            }
            return dataTable;
        }
        static public int AddLoacalDrivingLicenseApplication(int ApplicationID, int LicenseClassID)
        {
            int  LocalDrivingLicenseApplicationID = -1;
            SqlConnection connection = new SqlConnection(clsConnectionSetting.ConnectionString);
            string query = @"INSERT INTO LocalDrivingLicenseApplications(ApplicationID, LicenseClassID)
                            VALUES (@ApplicationID, @LicenseClassID)
                             SELECT SCOPE_IDENTITY();";
            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@ApplicationID", ApplicationID);
            command.Parameters.AddWithValue("@LicenseClassID", LicenseClassID);
            try
            {
                connection.Open();
                object result = command.ExecuteScalar();
                if (result != null && int.TryParse(result.ToString(), out int ID))
                    LocalDrivingLicenseApplicationID = ID;
                else
                    LocalDrivingLicenseApplicationID = -1;
            }
            catch { }
            finally
            {
                connection.Close();
            }
            return LocalDrivingLicenseApplicationID;
        }
        static public bool UpdateLoacalDrivingLicenseApplication(int LocalDrivingLicenseApplicationID,  int ApplicationID, int LicenseClassID)
        {
            int RowAffected = 0;
            SqlConnection connection = new SqlConnection(clsConnectionSetting.ConnectionString);
            string query = @"UPDATE LocalDrivingLicenseApplications
                             SET 
                             LocalDrivingLicenseApplicationID = @LocalDrivingLicenseApplicationID,
                             ApplicationID = @ApplicationID,
                             LicenseClassID = @LicenseClassID
                             WHERE LocalDrivingLicenseApplicationID = @LocalDrivingLicenseApplicationID";
            SqlCommand  command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@LocalDrivingLicenseApplicationID", LocalDrivingLicenseApplicationID);
            command.Parameters.AddWithValue("@ApplicationID", ApplicationID);
            command.Parameters.AddWithValue("@LicenseClassID", LicenseClassID);
            try
            {
                connection.Open();
                RowAffected = command.ExecuteNonQuery();
                if(RowAffected > 0)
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
        static public bool DeleteLoacalDrivingLicenseApplication(int LocalDrivingLicenseApplicationID)
        {
            int RowAffected = 0;
            SqlConnection connection = new SqlConnection(clsConnectionSetting.ConnectionString);
            string query = @"DELETE FROM LocalDrivingLicenseApplications
                             WHERE LocalDrivingLicenseApplicationID = @LocalDrivingLicenseApplicationID";
            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@LocalDrivingLicenseApplicationID", LocalDrivingLicenseApplicationID);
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
        public static bool DoesPassTestType(int LocalDrivingLicenseApplicationID, int TestTypeID)
        {
            bool Result = false;

            SqlConnection connection = new SqlConnection(clsConnectionSetting.ConnectionString);

            string query = @"SELECT top 1 TestResult
                     FROM LocalDrivingLicenseApplications 
                     INNER JOIN TestAppointments ON LocalDrivingLicenseApplications.LocalDrivingLicenseApplicationID = TestAppointments.LocalDrivingLicenseApplicationID 
                     INNER JOIN Tests ON TestAppointments.TestAppointmentID = Tests.TestAppointmentID
                     WHERE (LocalDrivingLicenseApplications.LocalDrivingLicenseApplicationID = @LocalDrivingLicenseApplicationID) 
                     AND (TestAppointments.TestTypeID = @TestTypeID)
                     ORDER BY TestAppointments.TestAppointmentID desc";

            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@LocalDrivingLicenseApplicationID", LocalDrivingLicenseApplicationID);
            command.Parameters.AddWithValue("@TestTypeID", TestTypeID);

            try
            {
                connection.Open();

                object result = command.ExecuteScalar();

                if (result != null && result != DBNull.Value)
                {
                    Result = Convert.ToBoolean(result);
                }
            }
            catch
            {
                Result = false;
            }
            finally
            {
                connection.Close();
            }

            return Result;
        }
        public static bool DoesAttendTestType(int LocalDrivingLicenseApplicationID, int TestTypeID)
        {
            bool IsFound = false;
            SqlConnection connection = new SqlConnection(clsConnectionSetting.ConnectionString);
            string query = @"SELECT Found=1 
                     FROM LocalDrivingLicenseApplications 
                     INNER JOIN TestAppointments ON LocalDrivingLicenseApplications.LocalDrivingLicenseApplicationID = TestAppointments.LocalDrivingLicenseApplicationID 
                     INNER JOIN Tests ON TestAppointments.TestAppointmentID = Tests.TestAppointmentID
                     WHERE (LocalDrivingLicenseApplications.LocalDrivingLicenseApplicationID = @LocalDrivingLicenseApplicationID) 
                     AND (TestAppointments.TestTypeID = @TestTypeID)";

            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@LocalDrivingLicenseApplicationID", LocalDrivingLicenseApplicationID);
            command.Parameters.AddWithValue("@TestTypeID", TestTypeID);

            try
            {
                connection.Open();
                object result = command.ExecuteScalar();
                if (result != null) 
                    IsFound = true;
            }
            catch 
            {
                IsFound = false; 
            }
            finally
            {
                connection.Close();
            }

            return IsFound;
        }
        public static byte TotalTrialsPerTest(int LocalDrivingLicenseApplicationID, int TestTypeID)
        {
            byte TotalTrials = 0;
            SqlConnection connection = new SqlConnection(clsConnectionSetting.ConnectionString);
            string query = @"SELECT Count(TestID) 
                     FROM LocalDrivingLicenseApplications 
                     INNER JOIN TestAppointments ON LocalDrivingLicenseApplications.LocalDrivingLicenseApplicationID = TestAppointments.LocalDrivingLicenseApplicationID 
                     INNER JOIN Tests ON TestAppointments.TestAppointmentID = Tests.TestAppointmentID
                     WHERE (LocalDrivingLicenseApplications.LocalDrivingLicenseApplicationID = @LocalDrivingLicenseApplicationID) 
                     AND (TestAppointments.TestTypeID = @TestTypeID)";

            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@LocalDrivingLicenseApplicationID", LocalDrivingLicenseApplicationID);
            command.Parameters.AddWithValue("@TestTypeID", TestTypeID);

            try
            {
                connection.Open();
                object result = command.ExecuteScalar();
                if (result != null && byte.TryParse(result.ToString(), out byte count))
                    TotalTrials = count;
            }
            catch 
            {
                TotalTrials = 0; 
            }
            finally { 
                connection.Close();
            }

            return TotalTrials;
        }
        public static bool IsThereAnActiveScheduledTest(int LocalDrivingLicenseApplicationID, int TestTypeID)
        {
            bool IsFound = false;
            SqlConnection connection = new SqlConnection(clsConnectionSetting.ConnectionString);
            string query = @"SELECT Found=1 FROM TestAppointments
                     WHERE LocalDrivingLicenseApplicationID = @LocalDrivingLicenseApplicationID 
                     AND TestTypeID = @TestTypeID 
                     AND IsLocked = 0";

            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@LocalDrivingLicenseApplicationID", LocalDrivingLicenseApplicationID);
            command.Parameters.AddWithValue("@TestTypeID", TestTypeID);

            try
            {
                connection.Open();
                object result = command.ExecuteScalar();
                if (result != null) 
                    IsFound = true;
            }
            catch
            {
                IsFound = false; 
            }
            finally 
            {
                connection.Close();
            }

            return IsFound;
        }
    }
}
