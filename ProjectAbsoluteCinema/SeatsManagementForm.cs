using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.Sql;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Runtime.Remoting.Metadata.W3cXsd2001;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ProjectAbsoluteCinema
{
    public partial class SeatsManagementForm : UserControl
    {
        string conn = @"Data Source=localhost\SQLEXPRESS;Initial Catalog=AbsoluteCinema;Integrated Security=True";
        private int roomId;
        private string roomName;
        public SeatsManagementForm()
        {
            InitializeComponent();
        }
        public SeatsManagementForm(int id)
        {

            InitializeComponent();
            roomId = id;
            panelAvailable.BackColor = Color.Green;

            panelSold.BackColor = Color.Red;

            panelBroken.BackColor = Color.Gray;

            panelScreen.BackColor = Color.WhiteSmoke;
            LoadRoomInfo();
            LoadBrokenSeats();
            DisplaySeats();

        }
        private void SeatsManagementForm_Load(object sender, EventArgs e)
        {
                
        }
        public void LoadRoomInfo()
        {
            using (SqlConnection connection = new SqlConnection(conn))
            {
                connection.Open();

                string query =
                    "SELECT * FROM Rooms " +
                    "WHERE id = @id";

                using (SqlCommand cmd = new SqlCommand(query, connection))
                {
                    cmd.Parameters.AddWithValue("@id", roomId);

                    SqlDataReader reader = cmd.ExecuteReader();

                    if (reader.Read())
                    {
                        roomName = reader["room_name"].ToString();

                        lblRoomName.Text = roomName;

                        int totalRows =
                            Convert.ToInt32(reader["total_rows"]);

                        int seatsPerRow =
                            Convert.ToInt32(reader["seats_per_row"]);

                        int totalSeats =
                            totalRows * seatsPerRow;

                        lblTotalSeats.Text =
                            totalSeats.ToString();

                        lblStatus.Text =
                            reader["status"].ToString();
                    }
                }
            }
        }
        public void LoadBrokenSeats()
        {
            using (SqlConnection connection = new SqlConnection(conn))
            {
                connection.Open();

                string query =
                    "SELECT COUNT(*) FROM Seats " +
                    "WHERE room_id = @roomId " +
                    "AND status = 'Broken'";

                using (SqlCommand cmd = new SqlCommand(query, connection))
                {
                    cmd.Parameters.AddWithValue("@roomId", roomId);

                    int brokenSeats =
                        Convert.ToInt32(cmd.ExecuteScalar());

                    lblBroken.Text =
                        brokenSeats.ToString();
                }
            }
        }
        public void DisplaySeats()
        {
            panelSeats.Controls.Clear();
            using (SqlConnection connection = new SqlConnection(conn))
            {
                connection.Open();

                string query =
                    "SELECT * FROM Seats " +
                    "WHERE room_id = @roomId";

                using (SqlCommand cmd = new SqlCommand(query, connection))
                {
                    cmd.Parameters.AddWithValue("@roomId", roomId);

                    SqlDataReader reader = cmd.ExecuteReader();

                    while (reader.Read())
                    {
                        int seatId = Convert.ToInt32(reader["id"]);

                        string seatNumber = reader["seat_name"].ToString();

                        string status =  reader["status"].ToString();

                        char rowLetter = seatNumber[0];

                        int row = rowLetter - 'A';

                        int col = Convert.ToInt32(seatNumber.Substring(1)) - 1;

                        CreateSeatButton( seatId,seatNumber,status, row, col);
                    }
                }
                LoadBrokenSeats();
            }
        }

        private void CreateSeatButton(int seatId,string seatNumber,string status,int row,int col)
        {
            Button seatButton = new Button();
            int startX = 30;
            int startY = 40;

            int seatWidth = 55;
            int seatHeight = 55;

            int gap = 10;

            seatButton.Location = new Point(
                startX + (col * (seatWidth + gap)),
                startY + (row * (seatHeight + gap))
            );
            seatButton.Width = seatWidth;
            seatButton.Height = seatHeight;

            seatButton.Text = seatNumber;

            seatButton.FlatStyle = FlatStyle.Flat;
            seatButton.FlatAppearance.BorderSize = 0;
            seatButton.FlatAppearance.MouseOverBackColor = seatButton.BackColor;
            seatButton.FlatAppearance.MouseDownBackColor = seatButton.BackColor;
            seatButton.ForeColor = Color.White;

            seatButton.Margin = new Padding(5);
            seatButton.Font = new Font("Segoe UI", 10, FontStyle.Bold);

            seatButton.Cursor = Cursors.Hand;

            if (status == "Available")
            {
                seatButton.BackColor = Color.Green;
            }
            else if (status == "Broken")
            {
                seatButton.BackColor = Color.Gray;
            }
            else if (status == "Sold")
            {
                seatButton.BackColor = Color.Red;
            }

            seatButton.Click += (s, e) =>
            {
                ChangeSeatStatus(seatId, status);
            };

            panelSeats.Controls.Add(seatButton);

        }
        private void ChangeSeatStatus(int seatId, string currentStatus)
        {
            if (currentStatus == "Sold")
            {
                MessageBox.Show("Ghế đã bán không thể chỉnh!");

                return;
            }

            if (MessageBox.Show("Đổi trạng thái ghế?","Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
            {
                return;
            }
            string newStatus = "";

            if (currentStatus == "Available")
            {
                newStatus = "Broken";
            }
            else
            {
                newStatus = "Available";
            }

            using (SqlConnection connection = new SqlConnection(conn))
            {
                connection.Open();

                string query =
                    "UPDATE Seats SET " +
                    "status = @status " +
                    "WHERE id = @id";

                using (SqlCommand cmd = new SqlCommand(query, connection))
                {
                    cmd.Parameters.AddWithValue("@status", newStatus);
                    cmd.Parameters.AddWithValue("@id", seatId);

                    cmd.ExecuteNonQuery();
                }
            }

            DisplaySeats();
        }

        private void btnGenerateSeats_Click(object sender, EventArgs e)
        {
            using (SqlConnection connection = new SqlConnection(conn))
            {
                connection.Open();
                string checkSeats = "SELECT COUNT(*) FROM Seats " + "WHERE room_id = @roomId";

                using (SqlCommand checkCmd =
                    new SqlCommand(checkSeats, connection))
                {
                    checkCmd.Parameters.AddWithValue("@roomId", roomId);

                    int count =
                        Convert.ToInt32(checkCmd.ExecuteScalar());

                    if (count > 0)
                    {
                        MessageBox.Show(
                            "Phòng này đã có ghế!"
                        );

                        return;
                    }
                }

                string roomQuery =
                    "SELECT total_rows, seats_per_row " +
                    "FROM Rooms WHERE id = @id";

                int totalRows = 0;
                int seatsPerRow = 0;

                using (SqlCommand cmd =
                    new SqlCommand(roomQuery, connection))
                {
                    cmd.Parameters.AddWithValue("@id", roomId);

                    SqlDataReader reader =
                        cmd.ExecuteReader();

                    if (reader.Read())
                    {
                        totalRows =
                            Convert.ToInt32(reader["total_rows"]);

                        seatsPerRow =
                            Convert.ToInt32(reader["seats_per_row"]);
                    }

                    reader.Close();
                }

                for (int row = 0; row < totalRows; row++)
                {
                    char rowLetter = (char)('A' + row);

                    for (int seat = 1; seat <= seatsPerRow; seat++)
                    {
                        string seatName =
                            rowLetter.ToString() + seat;

                        string insertQuery =
                            "INSERT INTO Seats " +
                            "(room_id, seat_name, status, create_date) " +
                            "VALUES " +
                            "(@roomId, @seatName, @status, @date)";

                        using (SqlCommand insertCmd =
                            new SqlCommand(insertQuery, connection))
                        {
                            insertCmd.Parameters.AddWithValue("@roomId", roomId);

                            insertCmd.Parameters.AddWithValue("@seatName", seatName);

                            insertCmd.Parameters.AddWithValue("@status", "Available");

                            insertCmd.Parameters.AddWithValue("@date", DateTime.Now);

                            insertCmd.ExecuteNonQuery();
                        }
                    }
                }

                MessageBox.Show("Tạo ghế thành công!");

                DisplaySeats();
                LoadBrokenSeats();
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            DisplaySeats();

            MessageBox.Show("Đã lưu mới sơ đồ ghế!");
        }
        public Action Onback;
        private void btnReturn_Click(object sender, EventArgs e)
        {
            Onback?.Invoke();
        }
    }
}
