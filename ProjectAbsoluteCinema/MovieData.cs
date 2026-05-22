using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProjectAbsoluteCinema
{
    internal class MovieData
    {
        string conn = @"Data Source=localhost\SQLEXPRESS;Initial Catalog=AbsoluteCinema;Integrated Security=True";
        public int ID { get; set; }
        public string MovieID { get; set; }
        public string MovieName { get; set; }
        public string Genre { get; set; }
        public int Duration { get; set; }
        public DateTime ReleaseDate { get; set; }
        public string Description { get; set; }
        public string Status { get; set; }
        public string Image { get; set; }
        public DateTime Date { get; set; }
        public List<MovieData> movieAvailablelistData()
        {
            List<MovieData> listdata = new List<MovieData>();
            using (SqlConnection connection = new SqlConnection(conn))
            {
                connection.Open();
                string selectdata = "SELECT * FROM Movies " + "WHERE delete_date IS NULL " + "AND status != 'Deleted'";
                using (SqlCommand command = new SqlCommand(selectdata, connection))
                {
                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            MovieData data = new MovieData();
                            data.ID = Convert.ToInt32(reader["id"]);
                            data.MovieID = reader["movie_id"].ToString();
                            data.MovieName = reader["movie_name"].ToString();
                            data.Genre = reader["genre"].ToString();
                            data.Duration = Convert.ToInt32(reader["duration"]);
                            data.ReleaseDate = Convert.ToDateTime(reader["release_date"]);
                            data.Description = reader["description"].ToString();
                            data.Status = reader["status"].ToString();
                            data.Image = reader["movie_img"].ToString();
                            data.Date = Convert.ToDateTime(reader["create_date"]);
                            listdata.Add(data);
                        }
                    }
                }
                return listdata;
            }
        }
    }
}
