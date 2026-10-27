using Microsoft.Data.SqlClient;
using System.Data;


namespace AspNetCore_CRUD_AdoNet.Models
{
    public class EmpRepository
    {
        public void AddEmployee(EmpModel obj)
        {
            var dbconfig = new ConfigurationBuilder().SetBasePath(Directory.GetCurrentDirectory()).AddJsonFile("appsettings.json").Build();
            string s = dbconfig["con1:dc"];
            SqlConnection conn=new SqlConnection(s);
            SqlCommand cmd=new SqlCommand("sp_add", conn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@empId", obj.Id);
            cmd.Parameters.AddWithValue("@empName", obj.Name);
            cmd.Parameters.AddWithValue("@empCity", obj.City);
            cmd.Parameters.AddWithValue("@empAdd", obj.Address);
            conn.Open();
            cmd.ExecuteNonQuery();
            conn.Close();
        }
        public void UpdateEmployee(EmpModel obj)
        {
            var dbconfig = new ConfigurationBuilder().SetBasePath(Directory.GetCurrentDirectory()).AddJsonFile("appsettings.json").Build();
            string s = dbconfig["con1:dc"];
            SqlConnection conn = new SqlConnection(s);
            SqlCommand cmd = new SqlCommand("sp_update", conn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@empId", obj.Id);
            cmd.Parameters.AddWithValue("@empName", obj.Name);
            cmd.Parameters.AddWithValue("@empCity", obj.City);
            cmd.Parameters.AddWithValue("@empAdd", obj.Address);
            conn.Open();
            cmd.ExecuteNonQuery();
            conn.Close();
        }
        public List<EmpModel> GetAllEmployees()
        {
            var dbconfig = new ConfigurationBuilder().SetBasePath(Directory.GetCurrentDirectory()).AddJsonFile("appsettings.json").Build();
            string s = dbconfig["con1:dc"];
            SqlConnection conn=new SqlConnection(s);
            SqlCommand cmd = new SqlCommand("sp_view", conn);
            cmd.CommandType= CommandType.StoredProcedure;
            SqlDataAdapter da=new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            conn.Open();
            da.Fill(dt);
            conn.Close();
            List<EmpModel> obj=new List<EmpModel>();
            foreach (DataRow dr in dt.Rows)
            {
                obj.Add(new EmpModel()
                {
                    Id = Convert.ToInt32(dr["ID"]),
                    Name = Convert.ToString(dr["Name"]),
                    City = Convert.ToString(dr["City"]),
                    Address = Convert.ToString(dr["Address"])
                });
            }
            return obj;
        }
        public void DeleteEmployee(int Id)
        {
            var dbconfig=new ConfigurationBuilder().SetBasePath(Directory.GetCurrentDirectory()).AddJsonFile("appsettings.json").Build();
            string s = dbconfig["con1:dc"];
            SqlConnection conn = new SqlConnection(s);
            SqlCommand cmd = new SqlCommand("sp_delete", conn);
            cmd.CommandType= CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@empId", Id);
            conn.Open();
            cmd.ExecuteNonQuery();
            conn.Close();
        }
    }
}
