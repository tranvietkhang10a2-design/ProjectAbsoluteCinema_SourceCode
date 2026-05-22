using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProjectAbsoluteCinema
{
    internal class StaffData
    {
        public int Id { get; set; }
        public string Username { get; set; }
        public string Password { get; set; }
        public string Role { get; set; }
        public string Status { get; set; }
        public List<StaffData> StaffListData()
        {
            List<StaffData> datalist = new List<StaffData>();
            using (SqlConnection connection = new SqlConnection(@"Data Source=localhost\SQLEXPRESS;Initial Catalog=AbsoluteCinema;Integrated Security=True"))
            {
                connection.Open();
                string selectdata = "SELECT * FROM Users WHERE role = 'Staff' AND status != 'Deleted'   ";
                using (SqlCommand command = new SqlCommand(selectdata, connection))
                {
                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read()) 
                        {
                            StaffData data = new StaffData();
                            data.Id = (int)reader[0];
                            data.Username = reader[1].ToString();
                            data.Password = reader[2].ToString();
                            data.Role = reader[3].ToString();
                            data.Status = reader[4].ToString();
                            datalist.Add(data);
                        }
                    }
                }
            }
            return datalist;
        }
    }
}
