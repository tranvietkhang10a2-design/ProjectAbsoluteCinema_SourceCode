using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.Sql;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ProjectAbsoluteCinema
{
    public partial class AddRoomForm : UserControl
    {
        string conn = @"Data Source=localhost\SQLEXPRESS;Initial Catalog=AbsoluteCinema;Integrated Security=True";
        public AddRoomForm()
        {
            InitializeComponent();
            DisplayData();
        }

        private void AddRoomForm_Load(object sender, EventArgs e)
        {

        }
        private int id = 0;
        public void DisplayData()
        {
            using (SqlConnection connection = new SqlConnection(conn))
            {
                connection.Open();

                string query =
                    "SELECT id, room_name, total_rows, seats_per_row, status " +
                    "FROM Rooms " +
                    "WHERE delete_date IS NULL";

                using (SqlDataAdapter adapter = new SqlDataAdapter(query, connection))
                {
                    DataTable table = new DataTable();

                    adapter.Fill(table);

                    dataGridView1.DataSource = table;
                }
            }
        }
        public void Null()
        {
            txtRoomName.Text = "";
            txtRows.Text = "";
            txtRowsSeats.Text = "";

            id = 0;
        }
        public Action OnDataChanged;
        private void btnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                if (txtRoomName.Text == "" ||
                    txtRows.Text == "" ||
                    txtRowsSeats.Text == "")
                {
                    MessageBox.Show("Please enter all fields!");
                    return;
                }

                if (!int.TryParse(txtRows.Text, out int rows))
                {
                    MessageBox.Show("Rows must be number!");
                    return;
                }

                if (!int.TryParse(txtRowsSeats.Text, out int seats))
                {
                    MessageBox.Show("Seats must be number!");
                    return;
                }

                using (SqlConnection connection = new SqlConnection(conn))
                {
                    connection.Open();

                    string check =
                        "SELECT COUNT(*) FROM Rooms " +
                        "WHERE room_name = @name " +
                        "AND delete_date IS NULL";

                    using (SqlCommand checkCmd = new SqlCommand(check, connection))
                    {
                        checkCmd.Parameters.AddWithValue("@name", txtRoomName.Text.Trim());

                        int count = Convert.ToInt32(checkCmd.ExecuteScalar());

                        if (count > 0)
                        {
                            MessageBox.Show("Room already exists!");
                            return;
                        }
                    }

                    string query =
                        "INSERT INTO Rooms " +
                        "(room_name, total_rows, seats_per_row, status, create_date) " +
                        "VALUES " +
                        "(@name, @rows, @seats, @status, @date)";

                    using (SqlCommand cmd = new SqlCommand(query, connection))
                    {
                        cmd.Parameters.AddWithValue("@name", txtRoomName.Text.Trim());
                        cmd.Parameters.AddWithValue("@rows", rows);
                        cmd.Parameters.AddWithValue("@seats", seats);
                        cmd.Parameters.AddWithValue("@status", "Available");
                        cmd.Parameters.AddWithValue("@date", DateTime.Now);

                        cmd.ExecuteNonQuery();

                        string getIdQuery = "SELECT MAX(id) FROM Rooms";

                        using (SqlCommand getIdCmd = new SqlCommand(getIdQuery, connection))
                        {
                            int roomId = Convert.ToInt32(getIdCmd.ExecuteScalar());

                            GenerateSeats(roomId, rows, seats);
                        }

                        MessageBox.Show("Added successfully!");
                        DisplayData();
                        Null();
                        OnDataChanged?.Invoke();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
        private void GenerateSeats(int roomId, int totalRows, int seatsPerRow)
        {
            using (SqlConnection connection = new SqlConnection(conn))
            {
                connection.Open();

                for (int row = 0; row < totalRows; row++)
                {
                    char rowLetter = (char)('A' + row);

                    for (int seat = 1; seat <= seatsPerRow; seat++)
                    {
                        string seatNumber = rowLetter.ToString() + seat;

                        string query ="INSERT INTO Seats " +"(room_id, seat_name, status, create_date) " +"VALUES " +"(@roomId, @seatName, @status, @date)";

                        using (SqlCommand cmd = new SqlCommand(query, connection))
                        {
                            cmd.Parameters.AddWithValue("@roomId", roomId);
                            cmd.Parameters.AddWithValue("@seatName", seatNumber);
                            cmd.Parameters.AddWithValue("@status", "Available");
                            cmd.Parameters.AddWithValue("@date", DateTime.Now);

                            cmd.ExecuteNonQuery();
                        }
                    }
                }
            }
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            try
            {
                if (id == 0)
                {
                    MessageBox.Show("Please select room!");
                    return;
                }

                using (SqlConnection connection = new SqlConnection(conn))
                {
                    connection.Open();

                    string check =
                        "SELECT COUNT(*) FROM Rooms " +
                        "WHERE room_name = @name " +
                        "AND id != @id " +
                        "AND delete_date IS NULL";

                    using (SqlCommand checkCmd = new SqlCommand(check, connection))
                    {
                        checkCmd.Parameters.AddWithValue("@name", txtRoomName.Text.Trim());
                        checkCmd.Parameters.AddWithValue("@id", id);

                        int count = Convert.ToInt32(checkCmd.ExecuteScalar());

                        if (count > 0)
                        {
                            MessageBox.Show("Room already exists!");
                            return;
                        }
                    }

                    string query =
                        "UPDATE Rooms SET " +
                        "room_name = @name, " +
                        "total_rows = @rows, " +
                        "seats_per_row = @seats, " +
                        "update_date = @updateDate " +
                        "WHERE id = @id";

                    using (SqlCommand cmd = new SqlCommand(query, connection))
                    {
                        cmd.Parameters.AddWithValue("@name", txtRoomName.Text.Trim());
                        cmd.Parameters.AddWithValue("@rows", Convert.ToInt32(txtRows.Text));
                        cmd.Parameters.AddWithValue("@seats", Convert.ToInt32(txtRowsSeats.Text));
                        cmd.Parameters.AddWithValue("@updateDate", DateTime.Now);
                        cmd.Parameters.AddWithValue("@id", id);

                        cmd.ExecuteNonQuery();

                        

                        MessageBox.Show("Updated successfully!");

                        DisplayData();
                        Null();
                        OnDataChanged?.Invoke();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            try
            {
                if (id == 0)
                {
                    MessageBox.Show("Please select room!");
                    return;
                }

                if (MessageBox.Show("Delete this room?","Confirm", MessageBoxButtons.YesNo,  MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    using (SqlConnection connection = new SqlConnection(conn))
                    {
                        connection.Open();

                        string query ="UPDATE Rooms SET " +"delete_date = @deleteDate, " + "status = @Status" + "WHERE id = @id";

                        using (SqlCommand cmd = new SqlCommand(query, connection))
                        {
                            cmd.Parameters.AddWithValue("@deleteDate", DateTime.Now);
                            cmd.Parameters.AddWithValue("@id", id);
                            cmd.Parameters.AddWithValue("@Status", "Deleted");

                            cmd.ExecuteNonQuery();

                            

                            MessageBox.Show("Deleted successfully!");

                            DisplayData();
                            Null();
                            OnDataChanged?.Invoke();

                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex != -1)
            {
                DataGridViewRow row = dataGridView1.Rows[e.RowIndex];

                id = Convert.ToInt32(row.Cells[0].Value);

                txtRoomName.Text = row.Cells[1].Value.ToString();
                txtRows.Text = row.Cells[2].Value.ToString();
                txtRowsSeats.Text = row.Cells[3].Value.ToString();
            }
        }

        private void btnReturn_Click(object sender, EventArgs e)
        {
            this.Parent.Controls.Remove(this);
            this.Dispose();
        }
    }
}
