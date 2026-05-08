using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DVDLDataAccessLayer
{
    public class clsInternationalLicenseData
    {
        static public bool GetInternationalLicenseByID(int InternationalLicenseID, ref int ApplicationID, 
            ref int DriverID, ref int IssuedUsingLocalLicenseID, ref DateTime IssueDate
            , ref DateTime ExpirationDate, ref bool IsActive, ref int CreatedByUserID)
        {
            bool IsFound = false;
            SqlConnection connection = new SqlConnection(clsConnectionSetting.ConnectionString);
            string query = "SELECT * FROM InternationalLicenses WHERE InternationalLicenseID = @InternationalLicenseID";
            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@InternationalLicenseID", InternationalLicenseID);
            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();
                if (reader.Read())
                {
                    IsFound = true;
                    InternationalLicenseID = (int)reader["InternationalLicenseID"];
                    ApplicationID = (int)reader["ApplicationID"];
                    DriverID = (int)reader["DriverID"];
                    IssuedUsingLocalLicenseID = (int)reader["IssuedUsingLocalLicenseID"];
                    IssueDate = (DateTime)reader["IssueDate"];
                    ExpirationDate = (DateTime)reader["ExpirationDate"];
                    IsActive = (bool)reader["IsActive"];
                    CreatedByUserID = (int)reader["CreatedByUserID"];
                }
            }
            catch { IsFound = false; }
            finally
            {
                connection.Close();
            }
            return IsFound;
        }
        static public DataTable GetAllInternationalLicenses()
        {
            DataTable dt = new DataTable();
            SqlConnection connection = new SqlConnection(clsConnectionSetting.ConnectionString);
            string query = @"SELECT InternationalLicenseID, ApplicationID, DriverID, 
                             IssuedUsingLocalLicenseID, IssueDate, ExpirationDate, IsActive
                             FROM InternationalLicenses
                             ORDER BY IsActive, ExpirationDate DESC"; 
            SqlCommand command = new SqlCommand (query, connection);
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
            return  dt;
        }
        static public DataTable GetDriverInternationalLicenses(int DriverID)
        {
            DataTable dt = new DataTable();
            SqlConnection connection = new SqlConnection(clsConnectionSetting.ConnectionString);
            string query = @"SELECT InternationalLicenseID, ApplicationID, 
                             IssuedUsingLocalLicenseID, IssueDate, ExpirationDate, IsActive
                             FROM InternationalLicenses WHERE DriverID = @DriverID
                             ORDER BY IsActive, ExpirationDate DESC";
            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue(@"DriverID", DriverID);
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
        static public int AddNewInternationalLicense(int ApplicationID,
             int DriverID,  int IssuedUsingLocalLicenseID, DateTime IssueDate
            , DateTime ExpirationDate, bool IsActive, int CreatedByUserID)
        {
            int InternationalLicenseID = -1;
            SqlConnection connection = new SqlConnection(clsConnectionSetting.ConnectionString);
            string query = @"UPDATE InternationalLicenses
                             SET IsActive = 0
                             WHERE DriverID = @DriverID
                             
                             INSERT INTO InternationalLicenses (ApplicationID, 
                             DriverID,IssuedUsingLocalLicenseID, IssueDate, ExpirationDate, IsActive, CreatedByUserID)
                            VALUES 
                            (@ApplicationID, 
                             @DriverID,@IssuedUsingLocalLicenseID, @IssueDate, @ExpirationDate, @IsActive, @CreatedByUserID)
                             SELECT SCOPE_IDENTITY();";
            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@ApplicationID", ApplicationID);
            command.Parameters.AddWithValue("@DriverID", DriverID);
            command.Parameters.AddWithValue("@IssuedUsingLocalLicenseID", IssuedUsingLocalLicenseID);
            command.Parameters.AddWithValue("@IssueDate", IssueDate);
            command.Parameters.AddWithValue("@ExpirationDate", ExpirationDate);
            command.Parameters.AddWithValue("@IsActive", IsActive);
            command.Parameters.AddWithValue("@CreatedByUserID", CreatedByUserID);
            try
            {
                connection.Open();
                object result = command.ExecuteScalar();
                if (result != null && int.TryParse(result.ToString(), out int insertedID))
                {
                    InternationalLicenseID = insertedID;
                }

            }
            catch { InternationalLicenseID = -1; }
            finally
            {
                connection.Close();
            }
            return  InternationalLicenseID;
        }
        static public bool UpdateInternationalLicense(int InternationalLicenseID, int ApplicationID,
     int DriverID, int IssuedUsingLocalLicenseID, DateTime IssueDate,
     DateTime ExpirationDate, bool IsActive, int CreatedByUserID)
        {
            int rowsAffected = 0;
            SqlConnection connection = new SqlConnection(clsConnectionSetting.ConnectionString);

            string query = @"UPDATE InternationalLicenses
                     SET ApplicationID = @ApplicationID,
                         DriverID = @DriverID,
                         IssuedUsingLocalLicenseID = @IssuedUsingLocalLicenseID,
                         IssueDate = @IssueDate,
                         ExpirationDate = @ExpirationDate,
                         IsActive = @IsActive,
                         CreatedByUserID = @CreatedByUserID
                     WHERE InternationalLicenseID = @InternationalLicenseID";

            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@InternationalLicenseID", InternationalLicenseID);
            command.Parameters.AddWithValue("@ApplicationID", ApplicationID);
            command.Parameters.AddWithValue("@DriverID", DriverID);
            command.Parameters.AddWithValue("@IssuedUsingLocalLicenseID", IssuedUsingLocalLicenseID);
            command.Parameters.AddWithValue("@IssueDate", IssueDate);
            command.Parameters.AddWithValue("@ExpirationDate", ExpirationDate);
            command.Parameters.AddWithValue("@IsActive", IsActive);
            command.Parameters.AddWithValue("@CreatedByUserID", CreatedByUserID);

            try
            {
                connection.Open();
                rowsAffected = command.ExecuteNonQuery();
            }
            catch { return false; }
            finally { connection.Close(); }

            return (rowsAffected > 0);
        }
        static public int GetActiveInternationalLicenseIDByDriverID(int DriverID)
        {
            int InternationalLicenseID = -1;
            SqlConnection connection = new SqlConnection(clsConnectionSetting.ConnectionString);

            string query = @"SELECT TOP 1 InternationalLicenseID FROM InternationalLicenses
                     WHERE DriverID = @DriverID AND IsActive = 1
                     AND GETDATE() BETWEEN IssueDate AND ExpirationDate
                     ORDER BY ExpirationDate DESC";

            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@DriverID", DriverID);

            try
            {
                connection.Open();
                object result = command.ExecuteScalar();

                if (result != null && int.TryParse(result.ToString(), out int id))
                {
                    InternationalLicenseID = id;
                }
            }
            catch { InternationalLicenseID = -1; }
            finally { connection.Close(); }

            return InternationalLicenseID;
        }
        public static DataTable GetInternationalLicenses(int DriverID)
        {
            DataTable dt = new DataTable();
            SqlConnection connection = new SqlConnection(clsConnectionSetting.ConnectionString);

            string query = @"SELECT InternationalLicenseID, ApplicationID, 
                     IssuedUsingLocalLicenseID, IssueDate, 
                     ExpirationDate, IsActive
                     FROM InternationalLicenses 
                     WHERE DriverID = @DriverID
                     ORDER BY InternationalLicenseID DESC";

            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@DriverID", DriverID);

            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();
                if (reader.HasRows) dt.Load(reader);
                reader.Close();
            }
            catch 
            {
            }
            finally
            {
                connection.Close();
            }

            return dt;
        }
    }
}
