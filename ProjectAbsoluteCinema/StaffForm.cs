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

namespace ProjectAbsoluteCinema
{
    public partial class StaffForm : UserControl
    {
        public StaffForm()
        {
            InitializeComponent();
            DataDisplay();
        }
        public void DataDisplay()
        {
            StaffData data = new StaffData();
            List<StaffData> datalist = data.StaffListData();
            dataGridView1.DataSource = datalist;
        }
        public bool Empty()
        {
            if (txtStaffPass.Text == "" || txtStaffUsername.Text == "" || cobStaffStatus.SelectedIndex == -1)
            {
                return true;
            }
            else
            {
                return false;
            }
        }
        private void btnStaffAdd_Click(object sender, EventArgs e)
        {
            if (Empty())
            {
                MessageBox.Show("Vui lòng điền đầy đủ thông tin!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else
            {
                using (SqlConnection connection = new SqlConnection(@"Data Source=localhost\SQLEXPRESS;Initial Catalog=AbsoluteCinema;Integrated Security=True"))
                {
                    connection.Open();
                    string selectusername = "SELECT * FROM Users WHERE Username = @Username";
                    using (SqlCommand checkuser = new SqlCommand(selectusername, connection))
                    {
                        checkuser.Parameters.AddWithValue("@Username", txtStaffUsername.Text.Trim());
                        SqlDataAdapter adapter = new SqlDataAdapter(checkuser);
                        DataTable table = new DataTable();
                        adapter.Fill(table);
                        if (table.Rows.Count > 0)
                        {
                            MessageBox.Show("Tên đăng nhập đã tồn tại!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                        else
                        {
                            string insertdata = "INSERT INTO Users (Username, Password, Role, Status, RegDate)" + "VALUES (@Username, @Password, @Role, @Status, @RegDate)";
                            using (SqlCommand cmd = new SqlCommand(insertdata, connection))
                            {
                                cmd.Parameters.AddWithValue("@Username", txtStaffUsername.Text.Trim());
                                cmd.Parameters.AddWithValue("@Password", txtStaffPass.Text.Trim());
                                cmd.Parameters.AddWithValue("@Role", "Staff");
                                cmd.Parameters.AddWithValue("@Status", cobStaffStatus.SelectedItem.ToString());
                                DateTime now = DateTime.Now;
                                cmd.Parameters.AddWithValue("@RegDate", now);
                                cmd.ExecuteNonQuery();
                                MessageBox.Show("Thêm nhân viên thành công!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                Null();
                                DataDisplay();
                            }
                        }
                    }
                }
            }
        }
        private int getID = 0;
        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex != -1)
            {
                DataGridViewRow row = dataGridView1.Rows[e.RowIndex];
                getID = (int)row.Cells[0].Value;
                txtStaffUsername.Text = row.Cells[1].Value.ToString();
                txtStaffPass.Text = row.Cells[2].Value.ToString();
                cobStaffStatus.SelectedItem = row.Cells[4].Value.ToString();
            }
        }
        
        private void btnStaffEdit_Click(object sender, EventArgs e)
        {
            if (Empty())
            {
                MessageBox.Show("Vui lòng điền đầy đủ thông tin!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else
            {
                if (DialogResult.Yes == MessageBox.Show("Bạn có chắc chắn muốn cập nhật nhân viên này?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question))
                {
                    using (SqlConnection connection = new SqlConnection(@"Data Source=localhost\SQLEXPRESS;Initial Catalog=AbsoluteCinema;Integrated Security=True"))
                    {
                        connection.Open();
                        string selectusername = "SELECT * FROM Users WHERE Username = @Username";
                        using (SqlCommand checkuser = new SqlCommand(selectusername, connection))
                        {
                            checkuser.Parameters.AddWithValue("@Username", txtStaffUsername.Text.Trim());
                            SqlDataAdapter adapter = new SqlDataAdapter(checkuser);
                            DataTable table = new DataTable();
                            adapter.Fill(table);
                            if (table.Rows.Count >= 2)
                            {
                                MessageBox.Show("Tên đăng nhập đã tồn tại!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            }
                            else
                            {
                                string updatedata = "UPDATE Users SET Username = @Username, Password = @Password, Status = @Status WHERE id = @Id";
                                using (SqlCommand cmd = new SqlCommand(updatedata, connection))
                                {
                                    cmd.Parameters.AddWithValue("@Username", txtStaffUsername.Text.Trim());
                                    cmd.Parameters.AddWithValue("@Password", txtStaffPass.Text.Trim());
                                    cmd.Parameters.AddWithValue("@Status", cobStaffStatus.SelectedItem.ToString());
                                    cmd.Parameters.AddWithValue("@Id", getID);
                                    cmd.ExecuteNonQuery();
                                    MessageBox.Show("Cập nhật nhân viên thành công!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                    Null();
                                    DataDisplay();
                                }
                            }
                        }
                    }
                }
            }
            if (Empty())
            {
                MessageBox.Show("Vui lòng điền đầy đủ thông tin!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else
            {
                if (DialogResult.Yes == MessageBox.Show("Bạn có chắc chắn muốn cập nhật nhân viên này?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question))
                {
                    using (SqlConnection connection = new SqlConnection(@"Data Source=localhost\SQLEXPRESS;Initial Catalog=AbsoluteCinema;Integrated Security=True"))
                    {
                        connection.Open();
                        string selectusername = "SELECT * FROM Users WHERE Username = @Username";
                        using (SqlCommand checkuser = new SqlCommand(selectusername, connection))
                        {
                            checkuser.Parameters.AddWithValue("@Username", txtStaffUsername.Text.Trim());
                            SqlDataAdapter adapter = new SqlDataAdapter(checkuser);
                            DataTable table = new DataTable();
                            adapter.Fill(table);
                            if (table.Rows.Count >= 2)
                            {
                                MessageBox.Show("Tên đăng nhập đã tồn tại!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            }
                            else
                            {
                                string updatedata = "UPDATE Users SET Username = @Username, Password = @Password, Status = @Status WHERE id = @Id";
                                using (SqlCommand cmd = new SqlCommand(updatedata, connection))
                                {
                                    cmd.Parameters.AddWithValue("@Username", txtStaffUsername.Text.Trim());
                                    cmd.Parameters.AddWithValue("@Password", txtStaffPass.Text.Trim());
                                    cmd.Parameters.AddWithValue("@Status", cobStaffStatus.SelectedItem.ToString());
                                    cmd.Parameters.AddWithValue("@Id", getID);
                                    cmd.ExecuteNonQuery();
                                    MessageBox.Show("Cập nhật nhân viên thành công!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                    Null();
                                    DataDisplay();
                                }
                            }
                        }
                    }
                }
            }
        }

        private void btnStaffDelete_Click(object sender, EventArgs e)
        {
            if (Empty())
            {
                MessageBox.Show("Vui lòng điền đầy đủ thông tin!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else
            {
                if (DialogResult.Yes == MessageBox.Show("Bạn có chắc chắn muốn xoá nhân viên này?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question))
                {
                    using (SqlConnection connection = new SqlConnection(@"Data Source=localhost\SQLEXPRESS;Initial Catalog=AbsoluteCinema;Integrated Security=True"))
                    {
                        connection.Open();
                        string deletedata = "UPDATE Users SET Status = @Status WHERE id = @Id";
                        using (SqlCommand cmd = new SqlCommand(deletedata, connection))
                        {
                            cmd.Parameters.AddWithValue("@Status", "Deleted");
                            cmd.Parameters.AddWithValue("@Id", getID);
                            cmd.ExecuteNonQuery();
                            MessageBox.Show("Xoá nhân viên thành công!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            Null();
                            DataDisplay();
                        }
                    }
                }
            }
        }
        public void Null()
        {
            txtStaffUsername.Text = "";
            txtStaffPass.Text = "";
            cobStaffStatus.SelectedIndex = -1;
        }
    }
}
