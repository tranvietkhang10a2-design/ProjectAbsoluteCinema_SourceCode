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
    public partial class RoomForm : UserControl
    {
        string conn = @"Data Source=localhost\SQLEXPRESS;Initial Catalog=AbsoluteCinema;Integrated Security=True";
        public RoomForm()
        {
            InitializeComponent();
            DisplayRooms();
        }

        private void RoomForm_Load(object sender, EventArgs e)
        {

        }
        public void DisplayRooms()
        {
            flowLayoutPanelRooms.Controls.Clear();

            using (SqlConnection connection = new SqlConnection(conn))
            {
                connection.Open();

                string query = "SELECT * FROM Rooms " + "WHERE delete_date IS NULL";

                using (SqlCommand cmd = new SqlCommand(query, connection))
                {
                    SqlDataReader reader = cmd.ExecuteReader();

                    while (reader.Read())
                    {
                        int roomId = Convert.ToInt32(reader["id"]);
                        string roomName = reader["room_name"].ToString();
                        int totalRows = Convert.ToInt32(reader["total_rows"]);
                        int seatsPerRow = Convert.ToInt32(reader["seats_per_row"]);

                        RoomCard(roomId, roomName, totalRows, seatsPerRow);
                    }
                }
            }
        }
        private SeatsManagementForm currentSeatForm;
        private void RoomCard(int id, string roomName, int rows, int seats)
        {
            Panel card = new Panel();
            card.Width = 220;
            card.Height = 150;
            card.BackColor = Color.FromArgb(40, 40, 40);
            card.Margin = new Padding(15);

            Label lblName = new Label();
            lblName.Text = roomName;
            lblName.ForeColor = Color.White;
            lblName.Font = new Font("Segoe UI", 14, FontStyle.Bold);
            lblName.Location = new Point(10, 10);
            lblName.AutoSize = true;

            Label lblInfo = new Label();
            lblInfo.Text = rows + " Rows - " + seats + " Seats";
            lblInfo.ForeColor = Color.Gainsboro;
            lblInfo.Location = new Point(10, 50);
            lblInfo.AutoSize = true;

            Button btnManage = new Button();
            btnManage.Text = "Manage Seats";
            btnManage.Width = 180;
            btnManage.Height = 35;
            btnManage.Location = new Point(15, 90);
            btnManage.BackColor = Color.RoyalBlue;
            btnManage.ForeColor = Color.White;
            btnManage.FlatStyle = FlatStyle.Flat;
            btnManage.Click += (s, e) =>
            {
                flowLayoutPanelRooms.Visible = false;
                btnRoom.Visible = false;
                currentSeatForm = new SeatsManagementForm(id);
                currentSeatForm.Dock = DockStyle.Fill;
                currentSeatForm.Onback = () =>
                {
                    this.Controls.Remove(currentSeatForm);
                    currentSeatForm.Dispose();
                    flowLayoutPanelRooms.Visible = true;
                    btnRoom.Visible = true;
                };

                this.Controls.Add(currentSeatForm);
                currentSeatForm.BringToFront();
            };

            card.Controls.Add(lblName);
            card.Controls.Add(lblInfo);
            card.Controls.Add(btnManage);

            flowLayoutPanelRooms.Controls.Add(card);
        }

        private void btnRoom_Click(object sender, EventArgs e)
        {
            AddRoomForm roomForm = new AddRoomForm();
            roomForm.Dock = DockStyle.Fill;
            roomForm.OnDataChanged = () =>
            {
                DisplayRooms();
            };
            this.Controls.Add(roomForm);
            roomForm.BringToFront();
        }

        private void flowLayoutPanelRooms_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
