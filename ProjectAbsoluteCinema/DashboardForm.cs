using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;

namespace ProjectAbsoluteCinema
{
    public partial class DashboardForm : UserControl
    {
        string conn = @"Data Source=localhost\SQLEXPRESS;Initial Catalog=AbsoluteCinema;Integrated Security=True";
        public DashboardForm()
        {
            InitializeComponent();
            DisplayAvailableMovies();
            DisplaySoldTickets();
            DisplayTodayRevenue();
            TodayMovies();
            LoadRevenueChart();
            LoadWeeklyRevenue();
            LoadTopTicketDay();
            LoadTopMovie();

        }

        public void DisplayAvailableMovies()
        {
            //using (SqlConnection connection = new SqlConnection(conn))
            //{
            //    connection.Open();
            //    string selectdata = "SELECT COUNT(id) AS avMovie " + "FROM Movies " + "WHERE status = 'Showing' " + "AND delete_date IS NULL";
            //    using (SqlCommand cmd = new SqlCommand(selectdata, connection))
            //    {
            //        SqlDataReader reader = cmd.ExecuteReader();
            //        if (reader.Read())
            //        {
            //            if (reader["avMovie"] != DBNull.Value)
            //            {
            //                decimal totalAVMovie = Convert.ToDecimal(reader["avMovie"]);
            //                lblAvailableMovie.Text = totalAVMovie.ToString();
            //            }
            //        }
            //    }
            //}
        }
        public void TodayMovies()
        {
            //using (SqlConnection connection = new SqlConnection(conn))
            //{
            //    connection.Open();

            //    string query = "SELECT COUNT(id) AS todayShows " + "FROM Movies " + "WHERE status = 'Showing' " + "AND delete_date IS NULL";

            //    using (SqlCommand cmd = new SqlCommand(query, connection))
            //    {
            //        SqlDataReader reader = cmd.ExecuteReader();

            //        if (reader.Read())
            //        {
            //            lblTodayMovie.Text = reader["todayShows"].ToString();
            //        }
            //    }
            //}
        }
        public void DisplaySoldTickets()
        {
            //using (SqlConnection connection = new SqlConnection(conn))
            //{
            //    connection.Open();

            //    string query =
            //        "SELECT COUNT(id) AS soldTickets " +
            //        "FROM BuyTickets " +
            //        "WHERE CAST(create_date AS DATE) = CAST(GETDATE() AS DATE)";

            //    using (SqlCommand cmd = new SqlCommand(query, connection))
            //    {
            //        SqlDataReader reader = cmd.ExecuteReader();

            //        if (reader.Read())
            //        {
            //            lblSoldTickets.Text = reader["soldTickets"].ToString();
            //        }
            //    }
            //}
        }
        public void DisplayTodayRevenue()
        {
            //using (SqlConnection connection = new SqlConnection(conn))
            //{
            //    connection.Open();

            //    string query =
            //        "SELECT SUM(price) AS todayRevenue " +
            //        "FROM BuyTickets " +
            //        "WHERE CAST(create_date AS DATE) = CAST(GETDATE() AS DATE)";

            //    using (SqlCommand cmd = new SqlCommand(query, connection))
            //    {
            //        SqlDataReader reader = cmd.ExecuteReader();

            //        if (reader.Read())
            //        {
            //            if (reader["todayRevenue"] != DBNull.Value)
            //            {
            //                decimal revenue = Convert.ToDecimal(reader["todayRevenue"]);

            //                lblTodayRevenue.Text =
            //                    revenue.ToString("#,##0") + " VNĐ";
            //            }
            //            else
            //            {
            //                lblTodayRevenue.Text = "0 VNĐ";
            //            }
            //        }
            //    }
            //}
        }
        private void LoadRevenueChart()
        {
            chart1.Series.Clear();
            chart1.Titles.Clear();

            chart1.Titles.Add("Doanh thu 7 ngày gần nhất");

            Series series = new Series("Revenue");
            series.ChartType = SeriesChartType.Column;
            series.Color = Color.DeepSkyBlue;

            using (SqlConnection connSql = new SqlConnection(conn))
            {
                connSql.Open();

                string query = @"SELECT  CAST(create_date AS DATE) AS Day, SUM(price) AS Revenue FROM BuyTickets WHERE create_date >= DATEADD(DAY, -7, GETDATE()) GROUP BY CAST(create_date AS DATE) ORDER BY Day";

                SqlCommand cmd = new SqlCommand(query, connSql);
                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    string day = Convert.ToDateTime(reader["Day"]).ToString("dd/MM");
                    decimal revenue = reader["Revenue"] == DBNull.Value ? 0 : Convert.ToDecimal(reader["Revenue"]);

                    series.Points.AddXY(day, revenue);
                }
            }
            chart1.Series.Add(series);
            chart1.ChartAreas[0].AxisX.Interval = 1;
            chart1.ChartAreas[0].AxisX.MajorGrid.Enabled = false;
            chart1.ChartAreas[0].AxisY.MajorGrid.LineColor = Color.LightGray;
            Series ticketSeries = new Series("Tickets");
            ticketSeries.ChartType = SeriesChartType.Column;
            series.ChartType = SeriesChartType.Spline;
            series.BorderWidth = 3;
        }
        private void chart1_Click(object sender, EventArgs e)
        {
            LoadRevenueChart();
        }

        private void DashboardForm_Load(object sender, EventArgs e)
        {

        }


        private void LoadWeeklyRevenue()
        {
            using (SqlConnection connSql = new SqlConnection(conn))
            {
                connSql.Open();

                string query = @" SELECT SUM(price) FROM BuyTickets WHERE create_date >= DATEADD(DAY, -7, GETDATE())";

                SqlCommand cmd = new SqlCommand(query, connSql);
                object result = cmd.ExecuteScalar();

                decimal revenue = result == DBNull.Value || result == null
                    ? 0
                    : Convert.ToDecimal(result);

                lblWeeklyRevenue.Text = revenue.ToString("#,##0") + " VNĐ";
            }
        }
        private void LoadTopTicketDay()
        {
            using (SqlConnection connSql = new SqlConnection(conn))
            {
                connSql.Open();

                string query = @" SELECT TOP 1 COUNT(id) AS TotalTickets FROM BuyTickets WHERE CAST(create_date AS DATE) = CAST(GETDATE() AS DATE) GROUP BY CAST(create_date AS DATE)";
                SqlCommand cmd = new SqlCommand(query, connSql);
                object result = cmd.ExecuteScalar();
                lblTopTickets.Text = (result == null || result == DBNull.Value)
                    ? "0"
                    : result.ToString();
            }
        }
        private void LoadTopMovie()
        {
            using (SqlConnection connSql = new SqlConnection(conn))
            {
                connSql.Open();

                string query = @" SELECT TOP 1 m.movie_name, COUNT(t.id) AS TotalTickets FROM Tickets t JOIN ShowTimes s ON t.showtime_id = s.id JOIN Movies m ON s.movie_id = m.id GROUP BY m.movie_name ORDER BY TotalTickets DESC";

                SqlCommand cmd = new SqlCommand(query, connSql);
                SqlDataReader reader = cmd.ExecuteReader();

                if (reader.Read())
                {
                    lblTopMovie.Text = reader["movie_name"].ToString();
                }
                else
                {
                    lblTopMovie.Text = "No data";
                }
            }
        }
    }
}
