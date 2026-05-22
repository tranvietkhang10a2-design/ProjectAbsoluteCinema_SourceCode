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
using System.Windows.Markup;

namespace ProjectAbsoluteCinema
{
    public partial class SignUpForm : Form
    {
        string connStr = @"Data Source=localhost\SQLEXPRESS;Initial Catalog=AbsoluteCinema;Integrated Security=True";
        public SignUpForm()
        {
            InitializeComponent();
            lblSignIn.MouseEnter += lblSignIn_MouseEnter;
            lblSignIn.MouseLeave += lblSignIn_MouseLeave;
        }
        private void lblSignIn_MouseEnter(object sender, EventArgs e)
        {
            lblSignIn.ForeColor = Color.Blue;
        }
        private void lblSignIn_MouseLeave(object sender, EventArgs e)
        {
            lblSignIn.ForeColor = Color.Black;
        }

        private void checkBoxShowPass_CheckedChanged(object sender, EventArgs e)
        {
            txtPass.PasswordChar = checkBoxShowPass.Checked ? '\0' : '*';
            txtPassConfirm.PasswordChar = checkBoxShowPass.Checked ? '\0' : '*';
        }

        private void lblClose_Click(object sender, EventArgs e)
        {
            if (DialogResult.Yes == MessageBox.Show("Bạn có chắc chắn muốn thoát?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question))
            {
                Application.Exit();
            }
                
        }

        private void btnReg_Click(object sender, EventArgs e)
        {
            if (txtUsername.Text == "" || txtPass.Text == "" || txtPassConfirm.Text == "")
            {
                MessageBox.Show("Vui lòng điền đầy đủ thông tin!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else if (txtPassConfirm.Text != txtPass.Text)
            {
                MessageBox.Show("Mật khẩu không khớp!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else if (txtPass.Text.Length < 6)
            {
                MessageBox.Show("Mật khẩu phải có ít nhất 6 ký tự!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else
            {
                using (SqlConnection connection = new SqlConnection(connStr))
                {
                    connection.Open();
                    string checkUsername = "SELECT * FROM Users WHERE username = @username";
                    using (SqlCommand checkuser = new SqlCommand(checkUsername, connection))
                    {
                        checkuser.Parameters.AddWithValue("@username", txtUsername.Text.Trim());
                        SqlDataAdapter adapter = new SqlDataAdapter(checkuser);
                        DataTable table = new DataTable();
                        adapter.Fill(table);
                        if (table.Rows.Count > 0)
                        {
                            MessageBox.Show("Tên đăng nhập đã tồn tại!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                        else
                        {
                            string insertdata = "INSERT INTO Users (username, password, role, status, RegDate) "+ 
                                "VALUES(@username, @password, @role, @status, @RegDate)";
                            DateTime now = DateTime.Now;
                            using (SqlCommand cmd = new SqlCommand(insertdata, connection))
                            {
                                cmd.Parameters.AddWithValue("@username", txtUsername.Text.Trim());
                                cmd.Parameters.AddWithValue("@password", txtPass.Text.Trim());
                                cmd.Parameters.AddWithValue("@role", "Customer");
                                cmd.Parameters.AddWithValue("@status", "Active");
                                cmd.Parameters.AddWithValue("@RegDate", now);
                                cmd.ExecuteNonQuery();
                                MessageBox.Show("Đăng ký thành công!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                FormLogin formLogin = new FormLogin();
                                formLogin.Show();
                                this.Hide();
                            }
                        }
                    }
                }
            }
        }

        private void lblSignIn_Click(object sender, EventArgs e)
        {
            FormLogin signin = new FormLogin();
            signin.Show();
            this.Hide();
        }

        private void SignUpForm_Load(object sender, EventArgs e)
        {

        }
    }
}
