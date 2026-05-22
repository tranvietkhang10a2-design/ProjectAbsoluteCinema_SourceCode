using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;
using System.Diagnostics.Eventing.Reader;

namespace ProjectAbsoluteCinema
{
    public partial class buyticketForm : UserControl
    {
        string conn =@"Data Source=localhost\SQLEXPRESS;Initial Catalog=AbsoluteCinema;Integrated Security=True;MultipleActiveResultSets=True";
        public buyticketForm()
        {
            InitializeComponent();
            LoadMovies();

        }
        private void LoadMovies()
        {
            flowLayoutPanelMovies.Controls.Clear();

            using (SqlConnection connection = new SqlConnection(conn))
            {
                connection.Open();
                string movieQuery = @"
                SELECT DISTINCT m.id,  m.movie_name, m.genre, m.movie_img FROM Movies m JOIN ShowTimes s ON m.id = s.movie_id WHERE s.status = 'Active'";

                using (SqlCommand movieCmd = new SqlCommand(movieQuery, connection))
                {
                    SqlDataReader movieReader = movieCmd.ExecuteReader();
                    while (movieReader.Read())
                    {
                        int movieId =Convert.ToInt32(movieReader["id"]);
                        string movieName = movieReader["movie_name"].ToString();
                        string genre = movieReader["genre"].ToString();
                        string imagePath = movieReader["movie_img"].ToString();
                        SuatChieuCard card = new SuatChieuCard();
                        card.Width = 300;
                        card.Height = 450;
                        card.SetMovieData(
                            movieName,
                            genre,
                            imagePath
                        );
                        card.OnSelectShowtime = OpenSeatSelection;
                        LoadShowtimesForMovie(
                            connection,
                            movieId,
                            card
                        );

                        flowLayoutPanelMovies
                            .Controls
                            .Add(card);
                    }
                    movieReader.Close();
                }
            }
        }

        private void LoadShowtimesForMovie( SqlConnection connection, int movieId, SuatChieuCard card)
        {
            string query = @"
            SELECT s.id, r.room_name, s.start_time FROM ShowTimes s JOIN Rooms r ON s.room_id = r.id WHERE s.movie_id = @movieId AND s.status = 'Active' ORDER BY s.start_time";
            using (SqlCommand cmd = new SqlCommand(query, connection))
            {
                cmd.Parameters.AddWithValue(
                    "@movieId",
                    movieId
                );

                SqlDataReader reader =
                    cmd.ExecuteReader();

                while (reader.Read())
                {
                    int showtimeId =
                        Convert.ToInt32(
                            reader["id"]);

                    string roomName =
                        reader["room_name"]
                        .ToString();

                    TimeSpan startTime =
                        (TimeSpan)
                        reader["start_time"];

                    card.AddShowtimeButton(
                        showtimeId,
                        roomName,
                        startTime
                    );
                }

                reader.Close();
            }
        }

        private SeatBookingForm currentSeatForm;

        private void OpenSeatSelection(
            int showtimeId)
        {
            flowLayoutPanelMovies.Visible = false;

            currentSeatForm = new SeatBookingForm(showtimeId);

            currentSeatForm.Dock = DockStyle.Fill;

            currentSeatForm.OnBack = () =>
            {
                this.Controls.Remove(
                    currentSeatForm);

                currentSeatForm.Dispose();

                flowLayoutPanelMovies.Visible =
                    true;
            };

            this.Controls.Add(currentSeatForm);

            currentSeatForm.BringToFront();
        }
        private void buyticketForm_Load(object sender, EventArgs e)
        {

        }

        private void flowLayoutPanelMovies_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
