using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.AxHost;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.TaskbarClock;

namespace ProjectAbsoluteCinema
{
    public partial class SuatChieu : UserControl
    {
        string conn = @"Data Source=localhost\SQLEXPRESS;Initial Catalog=AbsoluteCinema;Integrated Security=True";
        public SuatChieu()
        {
            InitializeComponent();
            ResetForm();
            cboPhim.SelectedIndexChanged += cboPhim_SelectedIndexChanged;
            cboRoom.SelectedIndexChanged += (s, e) => UpdatePreview();
            dataGridView1.CellFormatting += dataGridView1_CellFormatting;
            LoadMovies();
            LoadRooms();
            LoadShowtimes();
            LoadPoster();
        }
        private void LoadPoster()
        {
            if (cboPhim.SelectedItem == null) return;

            DataRowView row = cboPhim.SelectedItem as DataRowView;
            if (row == null) return;

            string path = row["movie_img"].ToString();

            try
            {
                if (!string.IsNullOrEmpty(path) && File.Exists(path))
                {
                    using (var img = Image.FromFile(path))
                    {
                        pictureBoxPoster.Image = new Bitmap(img);
                    }
                    pictureBoxPoster.SizeMode = PictureBoxSizeMode.StretchImage;
                }
                else
                {
                    pictureBoxPoster.Image = null;
                }
            }
            catch
            {
                pictureBoxPoster.Image = null;
            }
        }
        private void SuatChieu_Load(object sender, EventArgs e)
        {

        }
        private DataTable movieTable;
        private void LoadMovies()
        {
            using (SqlConnection connection = new SqlConnection(conn))
            {
                connection.Open();

                string query = "SELECT id, movie_name, movie_img, duration, genre FROM Movies";

                SqlDataAdapter da = new SqlDataAdapter(query, connection);
                movieTable = new DataTable();
                da.Fill(movieTable);

                cboPhim.DataSource = movieTable;
                cboPhim.DisplayMember = "movie_name";
                cboPhim.ValueMember = "id";
            }

            isLoaded = true;
        }
        bool isLoaded = false;
        private void LoadRooms()
        {
            using (SqlConnection conn = new SqlConnection(this.conn))
            {
                conn.Open();

                string query = "SELECT id, room_name FROM Rooms WHERE delete_date IS NULL";

                SqlDataAdapter da = new SqlDataAdapter(query, conn);
                DataTable dt = new DataTable();
                da.Fill(dt);

                cboRoom.DataSource = dt;
                cboRoom.DisplayMember = "room_name";
                cboRoom.ValueMember = "id";
            }
        }
        private void LoadShowtimes()
        {
            using (SqlConnection conn = new SqlConnection(this.conn))
            {
                conn.Open();

                string query = @"SELECT s.id, m.movie_name, r.room_name, s.show_date, s.start_time, s.end_time, s.price, s.status FROM ShowTimes s JOIN Movies m ON s.movie_id = m.id JOIN Rooms r ON s.room_id = r.id";
                SqlDataAdapter da = new SqlDataAdapter(query, conn);
                DataTable dt = new DataTable();
                da.Fill(dt);

                dataGridView1.DataSource = dt;
            }
        }
        private bool CheckOverlap(int roomId, DateTime date, TimeSpan start, TimeSpan end, int excludeId = 0)
        {
            using (SqlConnection conn = new SqlConnection(this.conn))
            {
                conn.Open();
                string query = @"SELECT COUNT(*)  FROM ShowTimes WHERE room_id = @roomId AND show_date = @date AND (@start < end_time AND @end > start_time) AND id <> @id";
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@roomId", roomId);
                    cmd.Parameters.AddWithValue("@date", date);
                    cmd.Parameters.Add("@start", SqlDbType.Time).Value = start;
                    cmd.Parameters.Add("@end", SqlDbType.Time).Value = end;
                    cmd.Parameters.AddWithValue("@id", excludeId);
                    return (int)cmd.ExecuteScalar() > 0;
                }
            }
        }
        private void ResetForm()
        {
            cboPhim.SelectedIndex = -1;
            cboRoom.SelectedIndex = -1;
            cboStatus.SelectedIndex = -1;

            txtPrice.Clear();

            dateTimePickerDayShow.Value = DateTime.Now;
            dateTimePickerTimeShow.Value = DateTime.Now;

            lblPreviewPhim.Text = "";
            lblPreviewGenre.Text = "";
            lblPreviewDuration.Text = "";
            lblPreviewPhong.Text = "";
            lblPreviewPrice.Text = "";
            lblPreviewShowTime.Text = "";

            pictureBoxPoster.Image = null;

            selectedId = 0;
        }
        private void UpdatePreview()
        {
            if (cboPhim.SelectedItem == null) return;

            DataRowView row = cboPhim.SelectedItem as DataRowView;
            if (row == null) return;

            string title = row["movie_name"].ToString();
            string genre = row["genre"].ToString();
            int duration = Convert.ToInt32(row["duration"]);

            lblPreviewPhim.Text = title;
            lblPreviewGenre.Text = genre;
            lblPreviewDuration.Text = duration + " phút";

            lblPreviewPhong.Text = cboRoom.Text;
            lblPreviewPrice.Text = txtPrice.Text;

            DateTime start = dateTimePickerDayShow.Value.Date.Add(dateTimePickerTimeShow.Value.TimeOfDay);

            DateTime end = start.AddMinutes(duration).AddMinutes(10);

            lblPreviewShowTime.Text = $"{start:HH:mm} - {end:HH:mm}";
        }

        private void cboPhim_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (!isLoaded) return;
            LoadPoster();
            UpdatePreview();
        }
        private int GetMovieDuration(int movieId)
        {
            using (SqlConnection conn = new SqlConnection(this.conn))
            {
                conn.Open();

                string query = "SELECT duration FROM Movies WHERE id=@id";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@id", movieId);
                    return Convert.ToInt32(cmd.ExecuteScalar());
                }
            }
        }
        private void btnAdd_Click(object sender, EventArgs e)
        {
            int movieId = Convert.ToInt32(cboPhim.SelectedValue);
            int roomId = Convert.ToInt32(cboRoom.SelectedValue);

            DateTime date = dateTimePickerDayShow.Value.Date;
            TimeSpan start = dateTimePickerTimeShow.Value.TimeOfDay;

            int duration = GetMovieDuration(movieId);

            TimeSpan cleaning = TimeSpan.FromMinutes(10);
            TimeSpan end = start.Add(TimeSpan.FromMinutes(duration)).Add(cleaning);

            if (CheckOverlap(roomId, date, start, end))
            {
                MessageBox.Show("Trùng suất chiếu trong phòng này!");
                return;
            }

            using (SqlConnection conn = new SqlConnection(this.conn))
            {
                conn.Open();

                string query = @"INSERT INTO ShowTimes (movie_id, room_id, show_date, start_time, end_time, price, status) VALUES (@movie, @room, @date, @start, @end, @price, @status)";
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@movie", movieId);
                    cmd.Parameters.AddWithValue("@room", roomId);
                    cmd.Parameters.AddWithValue("@date", date);
                    cmd.Parameters.AddWithValue("@start", start);
                    cmd.Parameters.AddWithValue("@end", end);
                    cmd.Parameters.AddWithValue("@price", Convert.ToDecimal(txtPrice.Text));
                    cmd.Parameters.AddWithValue("@status", cboStatus.SelectedItem.ToString());

                    cmd.ExecuteNonQuery();
                }
            }

            MessageBox.Show("Thêm suất chiếu thành công!");
            LoadShowtimes();
            ResetForm();
        }
        private int selectedId = 0;
        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (selectedId == 0)
            {
                MessageBox.Show("Chọn suất chiếu cần sửa!");
                return;
            }

            int movieId = Convert.ToInt32(cboPhim.SelectedValue);
            int roomId = Convert.ToInt32(cboRoom.SelectedValue);

            DateTime date = dateTimePickerDayShow.Value.Date;
            TimeSpan start = dateTimePickerTimeShow.Value.TimeOfDay;

            int duration = GetMovieDuration(movieId);
            TimeSpan cleaning = TimeSpan.FromMinutes(10);
            TimeSpan end = start.Add(TimeSpan.FromMinutes(duration)).Add(cleaning);

            if (CheckOverlap(roomId, date, start, end, selectedId))
            {
                MessageBox.Show("Bị trùng suất chiếu!");
                return;
            }

            using (SqlConnection conn = new SqlConnection(this.conn))
            {
                conn.Open();

                string query = @"UPDATE ShowTimes SET movie_id=@movie, room_id=@room, show_date=@date, start_time=@start, end_time=@end, price=@price, status = @status WHERE id=@id";
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@movie", movieId);
                    cmd.Parameters.AddWithValue("@room", roomId);
                    cmd.Parameters.AddWithValue("@date", date);
                    cmd.Parameters.AddWithValue("@start", start);
                    cmd.Parameters.AddWithValue("@end", end);
                    cmd.Parameters.AddWithValue("@price", Convert.ToDecimal(txtPrice.Text));
                    cmd.Parameters.AddWithValue("@status", cboStatus.SelectedItem.ToString());
                    cmd.Parameters.AddWithValue("@id", selectedId);

                    cmd.ExecuteNonQuery();
                }
            }

            MessageBox.Show("Cập nhật thành công!");
            LoadShowtimes();
            ResetForm();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (selectedId == 0)
            {
                MessageBox.Show("Chọn suất chiếu!");
                return;
            }
            if (MessageBox.Show("Xoá suất chiếu?", "Confirm",
                MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                using (SqlConnection conn = new SqlConnection(this.conn))
                {
                    conn.Open();

                    string query = "DELETE FROM ShowTimes WHERE id=@id";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@id", selectedId);
                        cmd.ExecuteNonQuery();
                    }
                }
                MessageBox.Show("Đã xoá!");
                LoadShowtimes();
                ResetForm();
            }
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dataGridView1.Rows[e.RowIndex];

                selectedId = Convert.ToInt32(row.Cells["id"].Value);

                cboPhim.Text = row.Cells["movie_name"].Value.ToString();
                cboRoom.Text = row.Cells["room_name"].Value.ToString();

                dateTimePickerDayShow.Value = Convert.ToDateTime(row.Cells["show_date"].Value);
                dateTimePickerTimeShow.Value = DateTime.Today.Add((TimeSpan)row.Cells["start_time"].Value);
                txtPrice.Text = row.Cells["price"].Value.ToString();
                cboStatus.SelectedItem = row.Cells["status"].Value?.ToString();
            }
        }

        private void cboRoom_SelectedIndexChanged(object sender, EventArgs e)
        {
            UpdatePreview();
        }

        private void dateTimePickerDayShow_ValueChanged(object sender, EventArgs e)
        {
            UpdatePreview();
        }

        private void dateTimePickerTimeShow_ValueChanged(object sender, EventArgs e)
        {
            UpdatePreview();
        }

        private void txtPrice_TextChanged(object sender, EventArgs e)
        {
            UpdatePreview();
        }

        private void dataGridView1_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (dataGridView1.Columns[e.ColumnIndex].Name == "status")
            {
                if (e.Value?.ToString() == "Cancelled")
                {
                    dataGridView1.Rows[e.RowIndex].DefaultCellStyle.BackColor = Color.LightCoral;
                }
                else if (e.Value?.ToString() == "Completed")
                {
                    dataGridView1.Rows[e.RowIndex].DefaultCellStyle.BackColor = Color.LightGray;
                }
            }
        }
    }
}
