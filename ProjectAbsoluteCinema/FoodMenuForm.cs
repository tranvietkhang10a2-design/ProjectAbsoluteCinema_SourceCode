using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;
using System.Data.SqlClient;
namespace ProjectAbsoluteCinema
{
    public partial class FoodMenuForm : UserControl
    {
        string conn = @"Data Source=localhost\SQLEXPRESS;Initial Catalog=AbsoluteCinema;Integrated Security=True";
        List<FoodData> menus = new List<FoodData>();
        string selectedImagePath = "";
        public FoodMenuForm()
        {
            InitializeComponent();
        }

        private void btnImport_Click(object sender, EventArgs e)
        {
            try
            {
                OpenFileDialog file = new OpenFileDialog();
                file.Filter = "Image Files (*.jpg;*.png)|*.jpg;*.png";

                if (file.ShowDialog() == DialogResult.OK)
                {
                    selectedImagePath = file.FileName;

                    pictureBox1.Image = Image.FromFile(selectedImagePath);
                    pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi tải ảnh: {ex}");
            }
        }
        private void ClearForm()
        {
            txtFoodName.Clear();
            txtPrice.Clear();
            pictureBox1.Image = null;
            selectedImagePath = "";
        }
        private void LoadGrid()
        {
            menus.Clear();
            dataGridView1.Rows.Clear();

            using (SqlConnection connSql = new SqlConnection(conn))
            {
                connSql.Open();

                string query = "SELECT * FROM FoodMenu";
                SqlCommand cmd = new SqlCommand(query, connSql);
                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    FoodData food = new FoodData()
                    {
                        Name = reader["Name"].ToString(),
                        Price = (decimal)reader["Price"],
                        ImagePath = reader["ImagePath"].ToString()
                    };

                    menus.Add(food);

                    dataGridView1.Rows.Add(food.Name, food.Price, food.ImagePath);
                }
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (txtFoodName.Text == "" || txtPrice.Text == "")
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin!");
                return;
            }

            using (SqlConnection connSql = new SqlConnection(conn))
            {
                connSql.Open();

                string query = "INSERT INTO FoodMenu (Name, Price, ImagePath) VALUES (@Name, @Price, @ImagePath)";

                SqlCommand cmd = new SqlCommand(query, connSql);
                cmd.Parameters.AddWithValue("@Name", txtFoodName.Text);
                cmd.Parameters.AddWithValue("@Price", decimal.Parse(txtPrice.Text));
                cmd.Parameters.AddWithValue("@ImagePath", selectedImagePath);

                cmd.ExecuteNonQuery();
            }

            LoadGrid();
            ClearForm();
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow == null) return;

            string oldName = dataGridView1.CurrentRow.Cells[0].Value.ToString();

            using (SqlConnection connSql = new SqlConnection(conn))
            {
                connSql.Open();

                string query = "UPDATE FoodMenu SET Name=@Name, Price=@Price, ImagePath=@ImagePath WHERE Name=@OldName";

                SqlCommand cmd = new SqlCommand(query, connSql);
                cmd.Parameters.AddWithValue("@Name", txtFoodName.Text);
                cmd.Parameters.AddWithValue("@Price", decimal.Parse(txtPrice.Text));
                cmd.Parameters.AddWithValue("@ImagePath", selectedImagePath);
                cmd.Parameters.AddWithValue("@OldName", oldName);

                cmd.ExecuteNonQuery();
            }

            LoadGrid();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow == null) return;

            string name = dataGridView1.CurrentRow.Cells[0].Value.ToString();

            using (SqlConnection connSql = new SqlConnection(conn))
            {
                connSql.Open();

                string query = "DELETE FROM FoodMenu WHERE Name=@Name";

                SqlCommand cmd = new SqlCommand(query, connSql);
                cmd.Parameters.AddWithValue("@Name", name);

                cmd.ExecuteNonQuery();
            }

            LoadGrid();
            ClearForm();
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            var row = dataGridView1.Rows[e.RowIndex];

            txtFoodName.Text = row.Cells[0].Value?.ToString();
            txtPrice.Text = row.Cells[1].Value?.ToString();

            selectedImagePath = row.Cells[2].Value?.ToString();

            if (!string.IsNullOrEmpty(selectedImagePath) && File.Exists(selectedImagePath))
            {
                pictureBox1.Image = Image.FromFile(selectedImagePath);
                pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            }
            else
            {
                pictureBox1.Image = null;
            }
        }

        private void panel3_Paint(object sender, PaintEventArgs e)
        {

        }

        private void FoodMenuForm_Load(object sender, EventArgs e)
        {
            dataGridView1.Columns.Add("Name", "Tên món");
            dataGridView1.Columns.Add("Price", "Giá");
            dataGridView1.Columns.Add("ImagePath", "Ảnh");

            LoadGrid();
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }
    }
}
