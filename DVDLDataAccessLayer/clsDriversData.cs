using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DVDLDataAccessLayer
{
    public class clsDriversData
    {
        static public bool GetDriversInfoByDriverID(int DriverID, ref int PersonID, ref int CreatedByUserID, ref DateTime CreatedDate)
        {
            bool IsFound = false;
            SqlConnection connection = new SqlConnection(clsConnectionSetting.ConnectionString);
            string query = @"SELECT * FROM Drivers
                             WHERE DriverID = @DriverID";
            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@DriverID", DriverID);
            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();
                if (reader.Read())
                {
                    IsFound = true;
                    PersonID = (int)reader["PersonID"];
                    CreatedByUserID = (int)reader["CreatedByUserID"];
                    CreatedDate = (DateTime)reader["CreatedDate"];
                }
            }
            catch { IsFound = false; }
            finally
            {
                connection.Close();
            }
            return IsFound;
        }
        static public bool GetDriversInfoByPersonID(int PersonID, ref int DriverID , ref int CreatedByUserID, ref DateTime CreatedDate)
        {
            bool IsFound = false;
            SqlConnection connection = new SqlConnection(clsConnectionSetting.ConnectionString);
            string query = @"SELECT * FROM Drivers
                             WHERE PersonID = @PersonID";
            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@PersonID", PersonID);
            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();
                if (reader.Read())
                {
                    IsFound = true;
                    DriverID = (int)reader["DriverID"];
                    CreatedByUserID = (int)reader["CreatedByUserID"];
                    CreatedDate = (DateTime)reader["CreatedDate"];
                }
            }
            catch { IsFound = false; }
            finally
            {
                connection.Close();
            }
            return IsFound;
        }
        static public DataTable GetAllDrivers()
        {
            DataTable dt = new DataTable();
            SqlConnection connection = new SqlConnection(clsConnectionSetting.ConnectionString);
            string query = @"SELECT * FROM Drivers_View ORDER BY FullName";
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
        static public int AddNewDriver(int PersonID, int CreatedByUserID)
        {
            int DriverID = -1;
            SqlConnection connection = new SqlConnection(clsConnectionSetting.ConnectionString);
            string qurey = @"INSERT INTO Drivers(PersonID, CreatedByUserID, CreatedDate)
                             VALUES
                             (@PersonID, @CreatedByUserID, @CreatedDate)
                             SELECT SCOPE_IDENTITY();";
            SqlCommand command = new SqlCommand(qurey, connection);
            command.Parameters.AddWithValue("@PersonID", PersonID);
            command.Parameters.AddWithValue("@CreatedByUserID", CreatedByUserID);
            command.Parameters.AddWithValue("@CreatedDate", DateTime.Now);
            try
            {
                connection.Open();
                object result = command.ExecuteScalar();
                if (result != null && int.TryParse(result.ToString(), out int ID))
                    DriverID = ID;
                else
                    DriverID = -1;
            }
            catch { }
            finally
            {
                connection.Close();
            }
            return DriverID;
        }
        static public bool UpdateDriver(int DriverID, int PersonID, int CreatedByUserID, DateTime CreatedDate)
        {
            int RowsAffected = 0;
            SqlConnection connection = new SqlConnection(clsConnectionSetting.ConnectionString);
            string query = @"UPDATE Drivers
                             SET 
                             PersonID = @PersonID,
                             CreatedByUserID = @CreatedByUserID, 
                             CreatedDate = @CreatedDate
                             WHERE DriverID = @DriverID";
            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@PersonID", PersonID);
            command.Parameters.AddWithValue("@CreatedByUserID", CreatedByUserID);
            command.Parameters.AddWithValue("@CreatedDate", DateTime.Now);
            command.Parameters.AddWithValue("@DriverID", DriverID);
            try
            {
                connection.Open();
                RowsAffected = command.ExecuteNonQuery();
            }
            catch { return false; }
            finally
            {
                connection.Close();
            }

            return (RowsAffected > 0);
        }
        public static DataTable GetLicenses(int DriverID)
        {
            DataTable dt = new DataTable();
            SqlConnection connection = new SqlConnection(clsConnectionSetting.ConnectionString);

            string query = @"SELECT LicenseID, ApplicationID, 
                     ClassName, IssueDate, ExpirationDate, IsActive
                     FROM Licenses 
                     INNER JOIN LicenseClasses ON Licenses.LicenseClass = LicenseClasses.LicenseClassID
                     WHERE DriverID = @DriverID
                     ORDER BY LicenseID DESC";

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
