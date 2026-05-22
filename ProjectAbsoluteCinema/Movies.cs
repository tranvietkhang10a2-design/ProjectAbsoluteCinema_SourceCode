using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ProjectAbsoluteCinema
{
    public partial class Movies : UserControl
    {
        public Movies()
        {
            InitializeComponent();
            DisplayData();
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
        }
        public void DisplayData()
        {
            MovieData data = new MovieData();
            List<MovieData> listdata =data.movieAvailablelistData();
            dataGridView1.DataSource = null;
            dataGridView1.DataSource = listdata;
            dataGridView1.Refresh();
        }

        private void btnImport_Click(object sender, EventArgs e)
        {
            try
            {
                OpenFileDialog file = new OpenFileDialog();
                string imagepath = "";
                file.Filter = "Image Files (*jpg; *.png)|*.jpg;*.png";
                if (file.ShowDialog() == DialogResult.OK)
                {
                    imagepath = file.FileName;
                    pictureBox1.ImageLocation = imagepath;
                    pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi tải ảnh: {ex}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnMovieAdd_Click(object sender, EventArgs e)
        {
            try
            {

                if (txtMovieID.Text == "" || txtMovieName.Text == "" || txtDuration.Text == "" || cobGenre.SelectedIndex == -1 || cboStatus.SelectedIndex == -1)
                {
                    MessageBox.Show("Vui lòng nhập đầy đủ thông tin!");
                    return;
                }

                if (pictureBox1.ImageLocation == null)
                {
                    MessageBox.Show("Vui lòng chọn ảnh phim!");
                    return;
                }
                if (!int.TryParse(txtDuration.Text, out int duration))
                {
                    MessageBox.Show("Thời lượng phải là số!");
                    return;
                }
                if (duration <= 0)
                {
                    MessageBox.Show("Thời lượng phải lớn hơn 0!");
                    return;
                }
                using (SqlConnection connection = new SqlConnection(@"Data Source=localhost\SQLEXPRESS;Initial Catalog=AbsoluteCinema;Integrated Security=True"))
                {
                    connection.Open();
                    string checkid = "SELECT COUNT(*) FROM Movies WHERE movie_id = @movieID";
                    using (SqlCommand addmovie = new SqlCommand(checkid, connection))
                    {
                        addmovie.Parameters.AddWithValue("@movieID", txtMovieID.Text.Trim());
                        int count = Convert.ToInt32(addmovie.ExecuteScalar());
                        if (count > 0)
                        {
                            MessageBox.Show("Mã phim này đã tồn tại!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            return;
                        }
                        else
                        {
                            string insertdata = "INSERT INTO Movies (movie_id, movie_name, genre, duration, release_date, description, movie_img, status,create_date)" +
                                                                "VALUES (@movieID, @movieName, @genre, @duration, @releaseDate, @description, @movieImg, @Status,@Date)";
                            string imagepath = Path.Combine(@"C:\Users\PC\Documents\Khang\Windows_Form\ProjectAbsoluteCinema\ProjectAbsoluteCinema\Movie_Directory\" + txtMovieID.Text.Trim() +  ".jpg");
                            string directorypath = Path.GetDirectoryName(imagepath);
                            if (!Directory.Exists(directorypath))
                            {
                                Directory.CreateDirectory(directorypath);
                            }
                            if (pictureBox1.ImageLocation != imagepath)
                            {
                                File.Copy(pictureBox1.ImageLocation, imagepath, true);
                            }
                            using (SqlCommand cmd = new SqlCommand(insertdata, connection))
                            {
                                cmd.Parameters.AddWithValue("@movieID", txtMovieID.Text.Trim());
                                cmd.Parameters.AddWithValue("@movieName", txtMovieName.Text.Trim());
                                cmd.Parameters.AddWithValue("@genre", cobGenre.SelectedItem.ToString());
                                cmd.Parameters.AddWithValue("@duration", duration);
                                cmd.Parameters.AddWithValue("@releaseDate", dateTimePicker1.Value); 
                                cmd.Parameters.AddWithValue("@description", richTextBoxDes.Text.Trim());
                                cmd.Parameters.AddWithValue("@movieImg", imagepath);
                                cmd.Parameters.AddWithValue("@Status", cboStatus.SelectedItem.ToString());
                                DateTime now = DateTime.Now;
                                cmd.Parameters.AddWithValue("@Date", now);
                                cmd.ExecuteNonQuery();
                                DisplayData();
                                Null();
                                MessageBox.Show("Thêm phim thành công!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            }
                        }
                    }

                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi thêm phim: {ex}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void cboStatus_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
        public void Null()
        {
            txtMovieID.Text = "";
            txtMovieName.Text = "";
            cobGenre.SelectedIndex = -1;
            txtDuration.Text = "";
            dateTimePicker1.Value = DateTime.Now;
            richTextBoxDes.Text = "";
            pictureBox1.ImageLocation = null;
            cboStatus.SelectedIndex = -1;
            id = 0;
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
        private int id = 0;
        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex != -1)
            {
                DataGridViewRow row = dataGridView1.Rows[e.RowIndex];
                id = (int)row.Cells[0].Value;
                txtMovieID.Text = row.Cells[1].Value.ToString();
                txtMovieName.Text = row.Cells[2].Value.ToString();
                cobGenre.SelectedItem = row.Cells[3].Value.ToString();
                txtDuration.Text = row.Cells[4].Value.ToString();
                dateTimePicker1.Value = Convert.ToDateTime(row.Cells[5].Value);
                richTextBoxDes.Text = row.Cells[6].Value.ToString();
                cboStatus.SelectedItem = row.Cells[7].Value.ToString();
                pictureBox1.ImageLocation = row.Cells[8].Value.ToString();
                
            }
        }

        private void btnMovieEdit_Click(object sender, EventArgs e)
        {
            try
            {
                if (id == 0)
                {
                    MessageBox.Show("Vui lòng chọn phim cần cập nhật!");
                    return;
                }
                if (txtMovieID.Text == "" || txtMovieName.Text == "" || txtDuration.Text == "" || cobGenre.SelectedIndex == -1 || cboStatus.SelectedIndex == -1)
                {
                    MessageBox.Show("Vui lòng nhập đầy đủ thông tin!");
                    return;
                }

                if (pictureBox1.ImageLocation == null)
                {
                    MessageBox.Show("Vui lòng chọn ảnh phim!");
                    return;
                }
                if (!int.TryParse(txtDuration.Text, out int duration))
                {
                    MessageBox.Show("Thời lượng phải là số!");
                    return;
                }
                if (duration <= 0)
                {
                    MessageBox.Show("Thời lượng phải lớn hơn 0!");
                    return;
                }
                if (MessageBox.Show("Bạn có chắc muốn cập nhật phim này?", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    using (SqlConnection connection = new SqlConnection(@"Data Source=localhost\SQLEXPRESS;Initial Catalog=AbsoluteCinema;Integrated Security=True"))
                    {
                        connection.Open();
                        string checkid = "SELECT COUNT(*) FROM Movies WHERE movie_id = @movieID AND id != @id";
                        string imagepath = Path.Combine(@"C:\Users\PC\Documents\Khang\Windows_Form\ProjectAbsoluteCinema\ProjectAbsoluteCinema\Movie_Directory\" + txtMovieID.Text.Trim() + ".jpg");
                        string directorypath = Path.GetDirectoryName(imagepath);
                        if (!Directory.Exists(directorypath))
                        {
                            Directory.CreateDirectory(directorypath);
                        }
                        if (pictureBox1.ImageLocation != imagepath)
                        {
                            File.Copy(pictureBox1.ImageLocation, imagepath, true);
                        }
                        using (SqlCommand addmovie = new SqlCommand(checkid, connection))
                        {
                            addmovie.Parameters.AddWithValue("@movieID", txtMovieID.Text.Trim());
                            addmovie.Parameters.AddWithValue("@id", id);
                            int count = Convert.ToInt32(addmovie.ExecuteScalar());
                            if (count > 0)
                            {
                                MessageBox.Show("Mã phim này đã tồn tại!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                                return;
                            }
                            else
                            {
                                string updatedata = "UPDATE Movies SET movie_id = @movieID, movie_name = @movieName, genre = @genre, duration = @duration, release_date = @releaseDate, description = @description, movie_img = @movieImg, status = @Status,update_date = @updateDate WHERE id = @id";
                                using (SqlCommand cmd = new SqlCommand(updatedata, connection))
                                {
                                    cmd.Parameters.AddWithValue("@movieID", txtMovieID.Text.Trim());
                                    cmd.Parameters.AddWithValue("@movieName", txtMovieName.Text.Trim());
                                    cmd.Parameters.AddWithValue("@genre", cobGenre.SelectedItem.ToString());
                                    cmd.Parameters.AddWithValue("@duration", duration);
                                    cmd.Parameters.AddWithValue("@releaseDate", dateTimePicker1.Value);
                                    cmd.Parameters.AddWithValue("@description", richTextBoxDes.Text.Trim());
                                    cmd.Parameters.AddWithValue("@movieImg", imagepath);
                                    cmd.Parameters.AddWithValue("@Status", cboStatus.SelectedItem.ToString());
                                    DateTime now = DateTime.Now;
                                    cmd.Parameters.AddWithValue("@updateDate", now);
                                    cmd.Parameters.AddWithValue("@id", id);
                                    cmd.ExecuteNonQuery();
                                    DisplayData();
                                    Null();
                                    MessageBox.Show("Cập nhật phim thành công!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                }
                            }
                        }

                    }
                }
                
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi cập nhật phim: {ex}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnMovieDelete_Click(object sender, EventArgs e)
        {
            try
            {
                if (id == 0)
                {
                    MessageBox.Show("Vui lòng chọn phim cần xoá!");
                    return;
                }
                if (MessageBox.Show("Bạn có chắc muốn xoá phim này?", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    using (SqlConnection connection = new SqlConnection(@"Data Source=localhost\SQLEXPRESS;Initial Catalog=AbsoluteCinema;Integrated Security=True"))
                    {
                        connection.Open();
                        string updatedata = "UPDATE Movies SET delete_date = @deleteDate , status = @Status WHERE id = @id";
                        using (SqlCommand cmd = new SqlCommand(updatedata, connection))
                        {
                            cmd.Parameters.AddWithValue("@Status", "Deleted");
                            DateTime now = DateTime.Now;
                            cmd.Parameters.AddWithValue("@deleteDate", now);
                            cmd.Parameters.AddWithValue("@id", id);
                            cmd.ExecuteNonQuery();
                            DisplayData();
                            Null();
                            MessageBox.Show("Xoá phim thành công!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                    } 
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi xoá phim: {ex}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void Movies_Load(object sender, EventArgs e)
        {

        }
    }
}
