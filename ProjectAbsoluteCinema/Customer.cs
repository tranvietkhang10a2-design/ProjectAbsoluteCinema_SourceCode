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
    public partial class Customer : Form
    {
        public Customer()
        {
            InitializeComponent();
            buyticketForm1.Visible = false;
            foodOrderForm1.Visible = false;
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

        private void btnPhim_Click(object sender, EventArgs e)
        {
            buyticketForm1.Visible = true;
            foodOrderForm1.Visible = false;
        }

        private void buyticketForm1_Load(object sender, EventArgs e)
        {

        }

        private void btnMenu_Click(object sender, EventArgs e)
        {
            buyticketForm1.Visible = false;
            foodOrderForm1.Visible = true;
        }

        private void btnPhim_Click_1(object sender, EventArgs e)
        {
            buyticketForm1.Visible = true;
            foodOrderForm1.Visible = false;
        }
    }
}
