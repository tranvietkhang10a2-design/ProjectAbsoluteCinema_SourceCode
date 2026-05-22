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
    public partial class FoodOrderForm : UserControl
    {
        string conn = @"Data Source=localhost\SQLEXPRESS;Initial Catalog=AbsoluteCinema;Integrated Security=True";
        List<FoodOrderItem> cart = new List<FoodOrderItem>();

        public FoodOrderForm()
        {
            InitializeComponent();
            LoadFoodCards();
        }

        private void FoodOrderForm_Load(object sender, EventArgs e)
        {
  
        }
        private List<FoodData> GetFoods()
        {
            List<FoodData> list = new List<FoodData>();

            using (SqlConnection connSql = new SqlConnection(conn))
            {
                connSql.Open();

                string query = "SELECT * FROM FoodMenu";
                SqlCommand cmd = new SqlCommand(query, connSql);
                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    list.Add(new FoodData
                    {
                        Name = reader["Name"].ToString(),
                        Price = (decimal)reader["Price"],
                        ImagePath = reader["ImagePath"].ToString()
                    });
                }
            }

            return list;
        }
        private void LoadFoodCards()
        {
            flowLayoutPanel1.Controls.Clear();

            foreach (var food in GetFoods())
            {
                FoodCard card = new FoodCard(food);

                card.OnQuantityChanged += (item) =>
                {
                    UpdateCart(item);
                };

                flowLayoutPanel1.Controls.Add(card);
            }
        }
        private void UpdateCart(FoodOrderItem item)
        {
            var existing = cart.FirstOrDefault(x => x.Food.Name == item.Food.Name);

            if (existing == null)
            {
                if (item.Quantity > 0)
                    cart.Add(new FoodOrderItem
                    {
                        Food = item.Food,
                        Quantity = item.Quantity
                    });
            }
            else
            {
                existing.Quantity = item.Quantity;

                if (existing.Quantity == 0)
                    cart.Remove(existing);
            }

            UpdateTotal();
            UpdateCartUI();
        }

        private void UpdateTotal()
        {
            decimal total = cart.Sum(x => x.TotalPrice);
            lblTotal.Text = total.ToString("N0") + " đ";
        }
        private void UpdateCartUI()
        {
            listBoxFoods.Items.Clear();
            foreach (var item in cart)
            {
                listBoxFoods.Items.Add($"{item.Food.Name} x{item.Quantity} - {item.TotalPrice:N0} đ");
            }
        }

        private void btnPayment_Click(object sender, EventArgs e)
        {
            if (cart.Count == 0)
            {
                MessageBox.Show("Giỏ hàng trống!");
                return;
            }

            SaveOrder();
        }
        int lastOrderId = -1;
        private void SaveOrder()
        {
            using (SqlConnection connSql = new SqlConnection(conn))
            {
                connSql.Open();
                SqlTransaction tran = connSql.BeginTransaction();

                try
                {

                    string insertOrder = @"INSERT INTO Orders (OrderDate, Total) OUTPUT INSERTED.Id VALUES (@date, @total)";

                    SqlCommand cmd = new SqlCommand(insertOrder, connSql, tran);
                    cmd.Parameters.AddWithValue("@date", DateTime.Now);
                    cmd.Parameters.AddWithValue("@total", cart.Sum(x => x.TotalPrice));
                    int orderId = (int)cmd.ExecuteScalar();
                    lastOrderId = orderId;
                    foreach (var item in cart)
                    {
                        string insertDetail = @"INSERT INTO OrderDetails (OrderId, FoodName, Quantity, Price) VALUES (@OrderId, @Name, @Qty, @Price)";

                        SqlCommand cmd2 = new SqlCommand(insertDetail, connSql, tran);
                        cmd2.Parameters.AddWithValue("@OrderId", orderId);
                        cmd2.Parameters.AddWithValue("@Name", item.Food.Name);
                        cmd2.Parameters.AddWithValue("@Qty", item.Quantity);
                        cmd2.Parameters.AddWithValue("@Price", item.TotalPrice);

                        cmd2.ExecuteNonQuery();
                    }
                    tran.Commit();
                    MessageBox.Show("Thanh toán thành công!");
                    cart.Clear();
                    UpdateCartUI();
                    UpdateTotal();
                }
                catch
                {
                    tran.Rollback();
                    MessageBox.Show("Thanh toán thất bại!");
                }
            }
        }
      

        private void btnPrint_Click(object sender, EventArgs e)
        {
            if (lastOrderId == -1)
            {
                MessageBox.Show("Chưa có hóa đơn!");
                return;
            }

            PrintPreviewDialog preview = new PrintPreviewDialog();
            preview.Document = printDocument1;

            preview.ShowDialog();
        }
        private void printDocument1_PrintPage(object sender, System.Drawing.Printing.PrintPageEventArgs e)
        {
            Font titleFont = new Font("Arial", 16, FontStyle.Bold);
            Font font = new Font("Arial", 12);

            float y = 20;

            e.Graphics.DrawString("HÓA ĐƠN THANH TOÁN", titleFont, Brushes.Black, 20, y);
            y += 40;

            using (SqlConnection connSql = new SqlConnection(conn))
            {
                connSql.Open();

                string query = "SELECT * FROM OrderDetails WHERE OrderId = @id";
                SqlCommand cmd = new SqlCommand(query, connSql);
                cmd.Parameters.AddWithValue("@id", lastOrderId);

                SqlDataReader reader = cmd.ExecuteReader();

                decimal total = 0;

                while (reader.Read())
                {
                    string name = reader["FoodName"].ToString();
                    int qty = (int)reader["Quantity"];
                    decimal price = (decimal)reader["Price"];

                    string line = $"{name} x{qty} = {price:N0} đ";
                    e.Graphics.DrawString(line, font, Brushes.Black, 20, y);
                    y += 25;

                    total += price;
                }

                y += 20;
                e.Graphics.DrawString("--------------------------------", font, Brushes.Black, 20, y);
                y += 30;

                e.Graphics.DrawString("TỔNG: " + total.ToString("N0") + " đ", titleFont, Brushes.Black, 20, y);
            }
        }
    }
}
