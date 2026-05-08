using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DVDLDataAccessLayer
{
    public class clsUserData
    {
        static public DataTable GetAllUsers()
        {
            DataTable UsersTable = new DataTable();
            SqlConnection connection = new SqlConnection(clsConnectionSetting.ConnectionString);
            string query = @"SELECT Users.UserID, Users.PersonID, People.FirstName + ' ' + People.SecondName + ' ' + People.ThirdName + ' ' + People.LastName AS FullName
                         , Users.UserName, Users.IsActive, Users.Password
                           FROM     People INNER JOIN
                           Users ON People.PersonID = Users.PersonID";
            SqlCommand command = new SqlCommand(query, connection);
            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();
                if (reader.HasRows)
                {
                    UsersTable.Load(reader);
                }
                reader.Close();
            }
            catch { }
            finally
            {
                connection.Close();
            }
            return UsersTable;
        }
        static public int AddNewUser(int PersonID, string UserName, string Password, bool IsActive)
        {
            int UserID = -1;
            SqlConnection connection = new SqlConnection(clsConnectionSetting.ConnectionString);
            string query = @"INSERT INTO Users(UserName, PersonID, Password, IsActive)
                             VALUES 
                             (@UserName, @PersonID, @Password, @IsActive)
                             SELECT SCOPE_IDENTITY();";
            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@PersonID", PersonID);
            command.Parameters.AddWithValue("@UserName", UserName);
            command.Parameters.AddWithValue("@Password", Password);
            command.Parameters.AddWithValue("@IsActive", IsActive);
            try
            {
                connection.Open();
                object result = command.ExecuteScalar();
                if (result != null && int.TryParse((result.ToString()), out int ID))
                    UserID = ID;
                else
                    UserID = -1;
            }
            catch { }
            finally
            {
                connection.Close();
            }
            return UserID;
        }
        static public bool UpdateUser(int UserID, int PersonID, string UserName, string Password, bool IsActive)
        {
            int RowAffected;
            SqlConnection connection = new SqlConnection(clsConnectionSetting.ConnectionString);
            string query = @"UPDATE Users
                             SET
                             UserName = @UserName, 
                             Password = @Password, 
                             IsActive = @IsActive
                             WHERE UserID = @UserID";
            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@UserID", UserID);
            command.Parameters.AddWithValue("@UserName", UserName);
            command.Parameters.AddWithValue("@Password", Password);
            command.Parameters.AddWithValue("@IsActive", IsActive);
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
        static public bool FindUser(ref int UserID, ref int PersonID, ref string UserName, ref bool IsActive)
        {
            bool IsFound = false;
            SqlConnection connection = new SqlConnection(clsConnectionSetting.ConnectionString);
            string query = @"SELECT UserID, PersonID, UserName, IsActive 
                     FROM Users
                     WHERE UserID = @UserID";
            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@UserID", UserID);
            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();
                if (reader.Read())
                {
                    IsFound = true;
                    UserID = (int)reader["UserID"];
                    PersonID = (int)reader["PersonID"]; 
                    UserName = (string)reader["UserName"];
                    IsActive = (bool)reader["IsActive"];
                }
                reader.Close();
            }
            catch { IsFound = false; }
            finally { connection.Close(); }
            return IsFound;
        }
        static public bool GetUserByUserID(int UserID,ref int PersonID,  ref string UserName,ref string Password, ref bool IsActive)
        {
            bool IsFound = false;
            SqlConnection connection = new SqlConnection(clsConnectionSetting.ConnectionString);
            string query = @"SELECT * FROM Users
                             WHERE UserID = @UserID";
            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@UserID", UserID);
            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();
                if (reader.Read())
                {
                    IsFound = true;
                    UserID = (int)reader["UserID"];
                    PersonID = (int)reader["PersonID"];
                    UserName = (string)reader["UserName"];
                    Password = (string)reader["Password"];
                    IsActive = (bool)reader["IsActive"];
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
        static public bool GetUserByPersonID( int PersonID, ref int UserID, ref string UserName, ref string Password, ref bool IsActive)
        {
            bool IsFound = false;
            SqlConnection connection = new SqlConnection(clsConnectionSetting.ConnectionString);
            string query = @"SELECT * FROM Users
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
                    UserID = (int)reader["UserID"];
                    PersonID = (int)reader["PersonID"];
                    UserName = (string)reader["UserName"];
                    Password = (string)reader["Password"];
                    IsActive = (bool)reader["IsActive"];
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
        static public bool GetUserByUserNameAndPassword(string UserName, string Password, ref int UserID, ref int PersonID, ref bool IsActive)
        {
            bool IsFound = false;
            SqlConnection connection = new SqlConnection(clsConnectionSetting.ConnectionString);
            string query = @"SELECT * FROM Users
                  WHERE UserName = @UserName AND Password = @Password";
            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@UserName", UserName);
            command.Parameters.AddWithValue("@Password", Password);
            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();
                if (reader.Read())
                {
                    IsFound = true;
                    UserID = (int)reader["UserID"];
                    PersonID = (int)reader["PersonID"];
                    UserName = (string)reader["UserName"];
                    Password = (string)reader["Password"];
                    IsActive = (bool)reader["IsActive"];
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
        static public bool DeleteUser(int UserID)
        {
            int RowAffected = 0;
            SqlConnection connection = new SqlConnection(clsConnectionSetting.ConnectionString);
            string query = @"DELETE FROM Users
                            WHERE UserID = @UserID";
            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@UserID", UserID);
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
        static public bool IsUserExist(int UserID)
        {
            SqlConnection connection = new SqlConnection(clsConnectionSetting.ConnectionString);
            string query = @"SELECT 1 FROM Users
                             WHERE UserID = @UserID";
            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("UserID", UserID);
            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();
                if (reader.Read())
                    return true;
            }
            catch { return false; }
            finally
            {
                connection.Close();
            }
            return false;
        }
        static public bool IsUserExist(string UserName)
        {
            SqlConnection connection = new SqlConnection(clsConnectionSetting.ConnectionString);
            string query = @"SELECT 1 FROM Users
                             WHERE UserName = @UserName";
            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("UserName", UserName);
            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();
                if (reader.Read())
                    return true;
            }
            catch { return false; }
            finally
            {
                connection.Close();
            }
            return false;
        }
        static public bool ChangePassword(int UserID, string NewPassword)
        {
            int RowAffected = 0;
            SqlConnection connection = new SqlConnection(clsConnectionSetting.ConnectionString);

            string query = @"UPDATE Users
                      SET Password = @Password
                      WHERE UserID = @UserID";

            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@UserID", UserID);
            command.Parameters.AddWithValue("@Password", NewPassword);

            try
            {
                connection.Open();
                RowAffected = command.ExecuteNonQuery();
            }
            catch 
            {
                return false;
            }
            finally
            {
                connection.Close();
            }

            return (RowAffected > 0);
        }



        public static bool IsUserExistForPersonID(int PersonID)
        {
            bool isFound = false;
            using (SqlConnection connection = new SqlConnection(clsConnectionSetting.ConnectionString))
            {
                string query = "SELECT Found=1 FROM Users WHERE PersonID = @PersonID";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@PersonID", PersonID);
                    try
                    {
                        connection.Open();
                        object result = command.ExecuteScalar();
                        if (result != null)
                        {
                            isFound = true;
                        }
                    }
                    catch { isFound = false; }
                }
            }
            return isFound;
        }
    }
}
