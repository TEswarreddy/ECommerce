using ECommerce.DataLayer.Entities;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Reflection;
using System.Web;
using System.Xml.Linq;
namespace ECommerce.DataLayer.Repositories
{
    public class UserRepository : IRepository<User>
    {
        private string ConString = "";

        public UserRepository()
        {
            ConString = System.Configuration.ConfigurationManager.ConnectionStrings["ECommerce"].ConnectionString;
        }
        public User Add(User entity)
        {
            SqlConnection con = new SqlConnection(ConString);
            con.ConnectionString = ConString;
            try
            {
                con.Open();
                SqlCommand cmd = con.CreateCommand();
                cmd.CommandType = System.Data.CommandType.StoredProcedure;
                cmd.CommandText = "AddUser";
                cmd.Connection = con;
                cmd.Parameters.Add(new SqlParameter("@Name", SqlDbType.NVarChar, 50));
                cmd.Parameters.Add(new SqlParameter("@DOB", SqlDbType.Date));
                cmd.Parameters.Add(new SqlParameter("@Email", SqlDbType.NVarChar, 50));
                cmd.Parameters.Add(new SqlParameter("@Mobile", SqlDbType.NChar, 10));
                cmd.Parameters.Add(new SqlParameter("@Gender", SqlDbType.NChar, 1));
                cmd.Parameters.Add(new SqlParameter("@Pass", SqlDbType.NVarChar, 50));
                cmd.Parameters.Add(new SqlParameter("@RolId", SqlDbType.SmallInt));
                
                cmd.Parameters["@Name"].Value = entity.Name;
                cmd.Parameters["@DOB"].Value = entity.DOB;
                cmd.Parameters["@Email"].Value = entity.Email;
                cmd.Parameters["@Mobile"].Value = entity.Mobile;
                cmd.Parameters["@Gender"].Value = entity.Gender;
                cmd.Parameters["@Pass"].Value = entity.Password;
                cmd.Parameters["@RolId"].Value = entity.RoleID;
                cmd.ExecuteNonQuery();

                return entity;


            }
            catch (SqlException ex)
            {
                throw ex;
            }
            finally
            {
                con.Close();
                con.Dispose();
            }
        }

       

        public IEnumerable<User> GetAll()
        {
            SqlConnection con = new SqlConnection();
            con.ConnectionString = ConString;

            try
            {
                con.Open();

                SqlCommand cmd = con.CreateCommand();
                cmd.CommandType = System.Data.CommandType.StoredProcedure;
                cmd.CommandText = "GetAllUsers";
                cmd.Connection = con;
                SqlDataReader reader = cmd.ExecuteReader();
                List<User> users = new List<User>();

                while (reader.Read())
                {
                    User user = new User();
                    user.Id = (int)reader[0];
                    user.Name = reader.GetString(1);
                    user.DOB = reader.GetDateTime(2);
                    user.Email = reader.GetString(3);
                    user.Mobile = reader.GetString(4);
                    user.Gender = reader.GetString(5);
                    user.RoleName = reader.GetString(6);
                    users.Add(user);
                }
                reader.Close();
                return users;
            }
            catch (SqlException ex)
            {
                throw ex;

            }
            finally
            {
                con.Close();
                con.Dispose();
            }
        }

        public User GetByID(int id)
        {
            SqlConnection con = new SqlConnection();
            con.ConnectionString = ConString;
            try
            {
                con.Open();
                SqlCommand cmd=con.CreateCommand();
                cmd.CommandType = System.Data.CommandType.StoredProcedure;
                cmd.CommandText = "GetUserById";
                cmd.Parameters.Add(new SqlParameter("@userid",SqlDbType.Int));
                cmd.Parameters["@userid"].Value=id;
                cmd.Connection = con;
                SqlDataReader reader = cmd.ExecuteReader();
                User user = new User();
                if (reader.Read())
                {
                    
                    user.Id = (int)reader[0];
                    user.Name = reader.GetString(1);
                    user.DOB = reader.GetDateTime(2);
                    user.Email = reader.GetString(3);
                    user.Mobile = reader.GetString(4);
                    user.Gender = reader.GetString(5);
                    user.RoleName = reader.GetString(6);
                    
                }
                return user;
            }
            catch(SqlException ex)
            {
                throw ex;
            }
            finally
            {
                con?.Close();
                con.Dispose();
            }
        }

        public IEnumerable<User> GetByName(string name)
        {
            SqlConnection con = new SqlConnection();
            con.ConnectionString = ConString;
            try
            {
                con.Open();
                SqlCommand cmd = con.CreateCommand();
                cmd.CommandType = System.Data.CommandType.StoredProcedure;
                cmd.CommandText = "GetUsersByName";
                cmd.Parameters.Add(new SqlParameter("@name", SqlDbType.NVarChar,50));
                cmd.Parameters["@name"].Value = name;
                cmd.Connection = con;
                SqlDataReader reader = cmd.ExecuteReader();
                List<User> users = new List<User>();
                while(reader.Read())
                {
                    User user = new User();
                    user.Id = (int)reader[0];
                    user.Name = reader.GetString(1);
                    user.DOB = reader.GetDateTime(2);
                    user.Email = reader.GetString(3);
                    user.Mobile = reader.GetString(4);
                    user.Gender = reader.GetString(5);
                    user.RoleName = reader.GetString(6);
                    users.Add(user);

                }
                return users;
            }
            catch (SqlException ex)
            {
                throw ex;
            }
            finally
            {
                con?.Close();
                con.Dispose();
            }
        }

        public User Update(User entity)
        {
            throw new NotImplementedException();
        }

        public bool Delete(int id)
        {
            SqlConnection con = new SqlConnection();
            con.ConnectionString = ConString;
            try
            {
                con.Open();
                SqlCommand cmd = con.CreateCommand();
                cmd.CommandType = System.Data.CommandType.StoredProcedure;
                cmd.CommandText = "DeleteUser";
                cmd.Parameters.Add(new SqlParameter("@userid", SqlDbType.Int));
                cmd.Parameters["@userid"].Value = id;
                cmd.Connection = con;
                int rowseffected= cmd.ExecuteNonQuery();
                if (rowseffected > 0)
                {
                    return true;
                }
                return false;
               
            }
            catch (SqlException ex)
            {
                throw ex;
            }
            finally
            {
                con?.Close();
                con.Dispose();
            }
        }

    }
}