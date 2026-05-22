using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ProjectAbsoluteCinema
{
    public partial class FormLogin : Form
    {
        public FormLogin()
        {
            InitializeComponent();
            lblCreateAcc.MouseEnter += lblCreateAcc_MouseEnter;
            lblCreateAcc.MouseLeave += lblCreateAcc_MouseLeave;

        }
        private void lblCreateAcc_MouseEnter(object sender, EventArgs e)
        {
            lblCreateAcc.ForeColor = Color.Blue;
        }
        private void lblCreateAcc_MouseLeave(object sender, EventArgs e)
        {
            lblCreateAcc.ForeColor = Color.Black;
        }
        private void frmMain_Load(object sender, EventArgs e)
        {

        }



        private void lblClose_Click(object sender, EventArgs e)
        {
            if (DialogResult.Yes == MessageBox.Show("Bạn có chắc chắn muốn thoát?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question))
            {
                Application.Exit();
            }
        }

        private void lblCreateAcc_Click(object sender, EventArgs e)
        {
            SignUpForm signup = new SignUpForm();
            signup.Show();
            this.Hide();
        }

        private void checkBoxShowPass_CheckedChanged(object sender, EventArgs e)
        {
            txtPassword.PasswordChar = checkBoxShowPass.Checked ? '\0' : '*';
        }

        private void btnLogIn_Click(object sender, EventArgs e)
        {
            if (txtUsername.Text == "" || txtPassword.Text == "")
            {
                MessageBox.Show("Vui lòng điền đầy đủ thông tin!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else
            {
                using (SqlConnection connection = new SqlConnection(@"Data Source=localhost\SQLEXPRESS;Initial Catalog=AbsoluteCinema;Integrated Security=True"))
                {
                    connection.Open();
                    string selectdata = "SELECT * FROM Users WHERE username = @username AND password = @password";
                    using (SqlCommand cmd = new SqlCommand(selectdata, connection))
                    {
                        cmd.Parameters.AddWithValue("@username", txtUsername.Text.Trim());
                        cmd.Parameters.AddWithValue("@password", txtPassword.Text.Trim());
                        SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                        DataTable table = new DataTable();

                        adapter.Fill(table);
                        if (table.Rows.Count > 0)
                        {
                            string role = table.Rows[0]["role"].ToString();
                            if (role == "Admin")
                            {
                                FormAdmin adminForm = new FormAdmin();
                                adminForm.Show();
                                this.Hide();
                            }
                            else if (role == "Staff")
                            {
                                if (table.Rows[0]["status"].ToString() == "Inactive" || (table.Rows[0]["status"].ToString() == "Deleted"))
                                {
                                    MessageBox.Show("Tài khoản của bạn đã bị vô hiệu hóa. Vui lòng liên hệ quản trị viên.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                                    return;
                                }
                                else
                                {
                                    StaffManagementForm staffForm = new StaffManagementForm();
                                    staffForm.Show();
                                    this.Hide();
                                }
                            }
                            else if (role == "Customer")
                            {
                                Customer customerform = new Customer();
                                customerform.Show();
                                this.Hide();
                            }
                            else
                            {
                                MessageBox.Show("Sai tên đăng nhập hoặc mật khẩu!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            }

                        }
                    }
                }
            }
        }
    }
}
