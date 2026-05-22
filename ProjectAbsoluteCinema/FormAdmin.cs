using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ProjectAbsoluteCinema
{
    public partial class FormAdmin : Form
    {
        public FormAdmin()
        {
            InitializeComponent();
            //dashboardForm1.Visible = false;
            staffForm1.Visible = false;
            movies1.Visible = false;
            roomForm1.Visible = false;
            suatChieu1.Visible = false;
            foodMenuForm1.Visible = false;
        }

        private void lblClose_Click(object sender, EventArgs e)
        {
            if (DialogResult.Yes == MessageBox.Show("Bạn có chắc chắn muốn thoát?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question))
            {
                Application.Exit();
            }
        }

        private void btnLogOut_Click(object sender, EventArgs e)
        {
            if (DialogResult.Yes == MessageBox.Show("Bạn có chắc chắn muốn đăng xuất?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question))
            {
                FormLogin formLogin = new FormLogin();
                formLogin.Show();
                this.Hide();
            }
        }

        private void btnDashBoard_Click(object sender, EventArgs e)
        {
            //dashboardForm1.Visible = true;
            staffForm1.Visible = false;
            movies1.Visible = false;
            roomForm1.Visible = false;
            suatChieu1.Visible = false;
            foodMenuForm1.Visible = false;
        }

        private void button4_Click(object sender, EventArgs e)
        {
            staffForm1.Visible = true;
            //dashboardForm1.Visible = false;
            movies1.Visible = false;
            roomForm1.Visible = false;
            suatChieu1.Visible = false;
            foodMenuForm1.Visible = false;
        }

        private void btnPhim_Click(object sender, EventArgs e)
        {
            movies1.Visible = true;
            //dashboardForm1.Visible = false;
            staffForm1.Visible = false;
            roomForm1.Visible = false;
            suatChieu1.Visible = false;
            foodMenuForm1.Visible = false;
        }

        private void btnCustomer_Click(object sender, EventArgs e)
        {

        }

        private void FormAdmin_Load(object sender, EventArgs e)
        {
            DashboardForm dashboardform = new DashboardForm();
            StaffForm staffform = new StaffForm();
            dashboardform.Hide();
            staffform.Hide();
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox4_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox5_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox3_Click(object sender, EventArgs e)
        {

        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void panel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void movies1_Load(object sender, EventArgs e)
        {

        }

        private void pictureBox6_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox7_Click(object sender, EventArgs e)
        {

        }

        private void dashboardForm1_Load(object sender, EventArgs e)
        {

        }

        private void staffForm1_Load(object sender, EventArgs e)
        {

        }

        private void btnRoom_Click(object sender, EventArgs e)
        {
            movies1.Visible = false;
            //dashboardForm1.Visible = false;
            staffForm1.Visible = false;
            roomForm1.Visible = true;
            suatChieu1.Visible = false;
            foodMenuForm1.Visible = false;
        }

        private void btnSuatChieu_Click(object sender, EventArgs e)
        {
            movies1.Visible = false;
            //dashboardForm1.Visible = false;
            staffForm1.Visible = false;
            roomForm1.Visible = false;
            suatChieu1.Visible = true;
            foodMenuForm1.Visible = false;
        }

        private void btnMenu_Click(object sender, EventArgs e)
        {
            foodMenuForm1.Visible = true;
            movies1.Visible = false;
            //dashboardForm1.Visible = false;
            staffForm1.Visible = false;
            roomForm1.Visible = false;
            suatChieu1.Visible = false;
        }

        private void foodMenuForm1_Load(object sender, EventArgs e)
        {

        }
    }
}
