using System.Data.SqlClient;
using System.Data;
using MantuAPi.Model;

namespace MantuAPi.DAL
{
    public class UserRepository : IUserRepository
    {
        private readonly string _connectionStrings;

        public UserRepository(IConfiguration config)
        {
            _connectionStrings = config.GetConnectionString("Crud");
        }

        public string delete(int id)
        {
            using SqlConnection con = new SqlConnection(_connectionStrings);
            using SqlCommand cmd = new SqlCommand("sp_Crud_User", con);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@Action", "Delete");
            cmd.Parameters.AddWithValue("@id", id);

            con.Open();
            cmd.ExecuteNonQuery();
            return "Deleted Successfully";
        }

        public List<User> GetAll()
        {
            List<User> list = new List<User>();
            using SqlConnection con = new SqlConnection(_connectionStrings);
            using SqlCommand cmd = new SqlCommand("sp_Crud_User", con);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@Action", "GetAll");

            con.Open();
            SqlDataReader dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                list.Add(new User
                {
                    id = Convert.ToInt32(dr["User_id"]),
                    name = dr["Name"].ToString(),
                    Phone = dr["Phone"].ToString(),
                    Email = dr["Email"].ToString(),
                    Password = dr["Password"].ToString(),
                    gender = dr["Gender"].ToString(),
                    Address = dr["Address"].ToString(),
                    Salary = Convert.ToDecimal(dr["Salary"]),
                    PhotoUrl = dr["PhotoUrl"].ToString(),
                    Launguage= dr["Launguage"].ToString(),
                    Department= dr["Department"].ToString(),
                });
            }
            return list;
        }
        public User GetById(int id)
        {

            User profile = null;
            using SqlConnection con = new SqlConnection(_connectionStrings);
            using SqlCommand cmd = new SqlCommand("sp_Crud_User", con);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@Action", "GetById");
            cmd.Parameters.AddWithValue("@id", id);

            con.Open();
            SqlDataReader dr = cmd.ExecuteReader();
            if (dr.Read())
            {
                profile = new User
                {
                    id = Convert.ToInt32(dr["User_id"]),
                    name = dr["Name"].ToString(),
                    Phone = dr["Phone"].ToString(),
                    Email = dr["Email"].ToString(),
                    Password = dr["Password"].ToString(),
                    gender = dr["Gender"].ToString(),
                    Address = dr["Address"].ToString(),
                    Salary = Convert.ToDecimal(dr["Salary"]),
                    PhotoUrl = dr["PhotoUrl"].ToString(),
                    Launguage = dr["Launguage"].ToString(),
                    Department = dr["Department"].ToString(),
                };
            }
            return profile;
        }

        public string Insert(User profile)
        {
            using SqlConnection con = new SqlConnection(_connectionStrings);
            using SqlCommand cmd = new SqlCommand("sp_Crud_User", con);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@Action", "Insert");
            cmd.Parameters.AddWithValue("@name", profile.name);
            cmd.Parameters.AddWithValue("@phone", profile.Phone);
            cmd.Parameters.AddWithValue("@email", profile.Email);
            cmd.Parameters.AddWithValue("@password", profile.Password);
            cmd.Parameters.AddWithValue("@gender", profile.gender);
            cmd.Parameters.AddWithValue("@address", profile.Address);
            cmd.Parameters.AddWithValue("@salary", profile.Salary);
            cmd.Parameters.AddWithValue("@photoUrl", profile.PhotoUrl);
            cmd.Parameters.AddWithValue("@launguage", profile.Launguage);
            cmd.Parameters.AddWithValue("@department", profile.Department); 
            con.Open();
            cmd.ExecuteNonQuery();
            return "Inserted Successfully";
        }

        public string Update(User profile)
        {
            using SqlConnection con = new SqlConnection(_connectionStrings);
            using SqlCommand cmd = new SqlCommand("sp_Crud_User", con);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@Action", "Update");
            cmd.Parameters.AddWithValue("@id", profile.id);
            cmd.Parameters.AddWithValue("@name", profile.name);
            cmd.Parameters.AddWithValue("@phone", profile.Phone);
            cmd.Parameters.AddWithValue("@email", profile.Email);
            cmd.Parameters.AddWithValue("@password", profile.Password);
            cmd.Parameters.AddWithValue("@gender", profile.gender);
            cmd.Parameters.AddWithValue("@address", profile.Address);
            cmd.Parameters.AddWithValue("@salary", profile.Salary);
            cmd.Parameters.AddWithValue("@photoUrl", profile.PhotoUrl);
            cmd.Parameters.AddWithValue("@launguage", profile.Launguage);
            cmd.Parameters.AddWithValue("@department", profile.Department);
            con.Open();
            cmd.ExecuteNonQuery();
            return "Updated Successfully";
        }
    }
}
