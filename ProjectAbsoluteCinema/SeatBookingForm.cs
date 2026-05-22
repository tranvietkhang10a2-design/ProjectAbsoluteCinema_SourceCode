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

namespace ProjectAbsoluteCinema
{
    public partial class SeatBookingForm : UserControl
    {
        string conn = @"Data Source=localhost\SQLEXPRESS;Initial Catalog=AbsoluteCinema;Integrated Security=True";
        private int showtimeId;
        private int roomId;
        private decimal ticketPrice;

        public Action OnBack;

        List<int> selectedSeats = new List<int>();
        public SeatBookingForm()
        {
            InitializeComponent();
        }
        public SeatBookingForm(int showtimeId)
        {
            InitializeComponent();
            panelSeats.AutoScroll = true;
            panelAvailable.BackColor = Color.Green;
            panelSold.BackColor = Color.Red;
            panelBroken.BackColor = Color.Gray;
            panelScreen.BackColor = Color.WhiteSmoke;
            panelSelected.BackColor = Color.Gold;
            this.showtimeId = showtimeId;

            LoadShowtimeInfo();
            DisplaySeats();
        }
        private void LoadShowtimeInfo()
        {
            using (SqlConnection connection = new SqlConnection(conn))
            {
                connection.Open();

                string query = @"
                SELECT s.room_id, s.price, m.movie_name, r.room_name, s.show_date, s.start_time FROM ShowTimes s JOIN Movies m ON s.movie_id = m.id JOIN Rooms r ON s.room_id = r.id WHERE s.id = @id";

                using (SqlCommand cmd = new SqlCommand(query, connection))
                {
                    cmd.Parameters.AddWithValue("@id", showtimeId);

                    SqlDataReader reader = cmd.ExecuteReader();

                    if (reader.Read())
                    {
                        roomId = Convert.ToInt32(reader["room_id"]);
                        ticketPrice = Convert.ToDecimal(reader["price"]);

                        lblMovie.Text = reader["movie_name"].ToString();

                        lblRoom.Text = "Phòng: " + reader["room_name"].ToString();

                        lblTime.Text = Convert.ToDateTime(reader["show_date"]).ToString("dd/MM/yyyy") + " " + reader["start_time"].ToString();
                        lblTicketPrice.Text = "Giá vé: " + ticketPrice.ToString("N0") + " VNĐ";
                        lblSelectedSeats.Text = "Ghế đã chọn: 0";
                        lblSeatNames.Text = "Ghế: -";
                        lblTotalPrice.Text = "Tổng tiền: 0 VNĐ";
                    }
                }
            }
        }
        private void DisplaySeats()
        {
            panelSeats.Controls.Clear();

            using (SqlConnection connection = new SqlConnection(conn))
            {
                connection.Open();

                string query = @"SELECT  s.id, s.seat_name, s.status AS seat_status, CASE WHEN bs.id IS NOT NULL THEN 'Sold' ELSE 'Available' END AS booking_status FROM Seats s LEFT JOIN BookedSeats bs ON s.id = bs.seat_id AND bs.showtime_id = @showtimeId WHERE s.room_id = @roomId";

                using (SqlCommand cmd = new SqlCommand(query, connection))
                {
                    cmd.Parameters.AddWithValue("@roomId", roomId);
                    cmd.Parameters.AddWithValue("@showtimeId", showtimeId);

                    SqlDataReader reader = cmd.ExecuteReader();

                    while (reader.Read())
                    {
                        int seatId = Convert.ToInt32(reader["id"]);
                        string seatName = reader["seat_name"].ToString();
                        string seatStatus = reader["seat_status"].ToString();
                        string bookingStatus = reader["booking_status"].ToString();
                        string finalStatus = seatStatus;
                        if (bookingStatus == "Sold")
                        {
                            finalStatus = "Sold";
                        }
                        CreateSeatButton(seatId, seatName, finalStatus);
                    }
                }
            }
        }
        private void CreateSeatButton( int seatId, string seatName, string status)
        {
            Button btn = new Button();
            int startX = 30;
            int startY = 30;
            int seatWidth = 55;
            int seatHeight = 55;
            int gap = 10;
            char rowLetter = seatName[0];
            int row = rowLetter - 'A';
            int col = Convert.ToInt32(seatName.Substring(1)) - 1;
            btn.Location = new Point(
                startX + (col * (seatWidth + gap)),
                startY + (row * (seatHeight + gap))
            );
            btn.Width = seatWidth;
            btn.Height = seatHeight;
            btn.Text = seatName;
            btn.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0;
            btn.ForeColor = Color.White;
            btn.Tag = status;
            if (status == "Available")
            {
                btn.BackColor = Color.Green;
            }
            else if (status == "Broken")
            {
                btn.BackColor = Color.Gray;
                btn.Enabled = false;
            }
            else if (status == "Sold")
            {
                btn.BackColor = Color.Red;
                btn.Enabled = false;
            }
            btn.Click += (s, e) =>
            {
                SelectSeat(btn, seatId);
            };
            panelSeats.Controls.Add(btn);
        }
        private void SelectSeat(Button btn, int seatId)
        {
            if (selectedSeats.Contains(seatId))
            {
                selectedSeats.Remove(seatId);

                string status = btn.Tag.ToString();

                if (status == "Available")
                {
                    btn.BackColor = Color.Green;
                }
            }
            else
            {
                selectedSeats.Add(seatId);

                btn.BackColor = Color.Gold;
            }
            lblSelectedSeats.Text = "Ghế đã chọn: " + selectedSeats.Count;
            lblTotalPrice.Text = "Tổng tiền: " + (selectedSeats.Count * ticketPrice).ToString("N0") + " VNĐ";
            List<string> seatNames = new List<string>();

            foreach (Button button in panelSeats.Controls.OfType<Button>())
            {
                if (button.BackColor == Color.Gold)
                {
                    seatNames.Add(button.Text);
                }
            }
            lblSeatNames.Text = "Ghế: " + string.Join(", ", seatNames);
        }
        private void SeatBookingForm_Load(object sender, EventArgs e)
        {

        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            OnBack?.Invoke();
        }
        private int lastTicketId = 0;
        private void btnPayment_Click(object sender, EventArgs e)
        {
            if (selectedSeats.Count == 0)
            {
                MessageBox.Show("Vui lòng chọn ghế!");
                return;
            }

            if (MessageBox.Show("Xác nhận thanh toán?", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
            {
                return;
            }

            using (SqlConnection connection = new SqlConnection(conn))
            {
                connection.Open();
                SqlTransaction transaction = connection.BeginTransaction();
                try
                {
                    decimal total = selectedSeats.Count * ticketPrice;
                    string insertTicket = @"INSERT INTO Tickets (showtime_id, staff_name, total_price, created_date) OUTPUT INSERTED.ID VALUES ( @showtime, @staff, @total, GETDATE())";
                    int ticketId = 0;
                    using (SqlCommand cmd = new SqlCommand(insertTicket, connection, transaction))
                    {
                        cmd.Parameters.AddWithValue("@showtime", showtimeId);
                        cmd.Parameters.AddWithValue("@staff", "Staff");
                        cmd.Parameters.AddWithValue("@total", total);
                        ticketId =
                            Convert.ToInt32(cmd.ExecuteScalar());
                    }
                    lastTicketId = ticketId;
                    invoiceSeats = "";

                    foreach (int seatId in selectedSeats)
                    {
                        string getSeat = "SELECT seat_name FROM Seats WHERE id=@id";

                        using (SqlCommand seatCmd = new SqlCommand(getSeat, connection, transaction))
                        {
                            seatCmd.Parameters.AddWithValue("@id", seatId);
                            invoiceSeats +=
                                seatCmd.ExecuteScalar().ToString() + " ";
                        }
                    }
                    invoiceTotal = total;
                    foreach (int seatId in selectedSeats)
                    {
                        string insertDetail = @" INSERT INTO TicketDetail ( ticket_id,seat_id, price) VALUES( @ticket, @seat, @price )";
                        using (SqlCommand cmd =
                            new SqlCommand(insertDetail, connection, transaction))
                        {
                            cmd.Parameters.AddWithValue("@ticket", ticketId);
                            cmd.Parameters.AddWithValue("@seat", seatId);
                            cmd.Parameters.AddWithValue("@price", ticketPrice);
                            cmd.ExecuteNonQuery();
                        }
                        string bookSeat = @"INSERT INTO BookedSeats(showtime_id, seat_id, status, create_date) VALUES (@showtime, @seat, 'Sold', GETDATE())";

                        using (SqlCommand cmd = new SqlCommand(bookSeat, connection, transaction))
                        {
                            cmd.Parameters.AddWithValue("@showtime", showtimeId);
                            cmd.Parameters.AddWithValue("@seat", seatId);
                            cmd.ExecuteNonQuery();
                        }
                    }
                    transaction.Commit();
                    MessageBox.Show("Thanh toán thành công!");
                    selectedSeats.Clear();
                    lblSeatNames.Text = "Ghế: -";
                    lblSelectedSeats.Text = "Ghế đã chọn: 0";
                    lblTotalPrice.Text = "Tổng tiền: 0 VNĐ";
                    DisplaySeats();
                }
                catch (Exception ex)
                {
                    transaction.Rollback();

                    MessageBox.Show(ex.Message);
                }
            }
        }
        private string invoiceSeats = "";
        private decimal invoiceTotal = 0;
        private void btnPrint_Click(object sender, EventArgs e)
        {
            if (lastTicketId == 0)
            {
                MessageBox.Show("Chưa có hoá đơn!");
                return;
            }
            printPreviewDialog1.Document = printDocument1;
            printPreviewDialog1.ShowDialog();
        }

        private void printDocument1_PrintPage(object sender, System.Drawing.Printing.PrintPageEventArgs e)
        {
            Graphics g = e.Graphics;
            Font titleFont = new Font("Segoe UI", 18, FontStyle.Bold);
            Font normalFont = new Font("Segoe UI", 12);
            Font boldFont = new Font("Segoe UI", 12, FontStyle.Bold);
            int y = 40;
            g.DrawString("ABSOLUTE CINEMA", titleFont, Brushes.Black, 80, y);
            y += 60;
            g.DrawString("Mã hoá đơn: " + lastTicketId, normalFont, Brushes.Black, 40, y);
            y += 35;
            g.DrawString("Phim: " + lblMovie.Text, normalFont, Brushes.Black, 40, y);
            y += 35;
            g.DrawString(lblRoom.Text, normalFont, Brushes.Black, 40, y);
            y += 35;
            g.DrawString("Suất chiếu: " + lblTime.Text, normalFont, Brushes.Black, 40, y);
            y += 35;
            g.DrawString("Ghế: " + invoiceSeats, normalFont, Brushes.Black, 40, y);
            y += 35;
            g.DrawString("Giá vé: " + ticketPrice.ToString("N0") + " VNĐ", normalFont, Brushes.Black, 40, y);
            y += 35;
            g.DrawString("Tổng tiền: " + invoiceTotal.ToString("N0") + " VNĐ", boldFont, Brushes.Black, 40, y);
            y += 60;
            y += 60;
            g.DrawString("Ngày in: " + DateTime.Now.ToString("dd/MM/yyyy HH:mm"), normalFont, Brushes.Black, 40, y);
            y += 40;
            g.DrawString("Cảm ơn quý khách!", boldFont, Brushes.Black, 80, y);
        }
    }
}
