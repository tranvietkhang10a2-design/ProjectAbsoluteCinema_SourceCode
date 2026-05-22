using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ProjectAbsoluteCinema
{

    public partial class FoodCard : UserControl
    {
        public FoodData Food { get; set; }
        public int Quantity { get; set; } = 0;

        public event Action<FoodOrderItem> OnQuantityChanged;

        public FoodCard()
        {
            InitializeComponent();
        }
        public FoodCard(FoodData food)
        {
            InitializeComponent();

            SetData(food);
        }

        private void SetData(FoodData food)
        {
            Food = food;

            lblName.Text = food.Name;
            lblPrice.Text = food.Price.ToString("N0") + " đ";

            if (File.Exists(food.ImagePath))
                pictureBox1.Image = Image.FromFile(food.ImagePath);

            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;

            UpdateUI();
        }

        private void FoodCard_Load(object sender, EventArgs e)
        {

        }

        

        private void btnPlus_Click(object sender, EventArgs e)
        {
            Quantity++;
            UpdateUI();
        }

        private void btnMinus_Click(object sender, EventArgs e)
        {
            if (Quantity > 0)
                Quantity--;

            UpdateUI();
        }

        private void UpdateUI()
        {
            lblQuantity.Text = Quantity.ToString();

            if (Food == null) return; 

            OnQuantityChanged?.Invoke(new FoodOrderItem
            {
                Food = Food,
                Quantity = Quantity
            });
        }

    }
}
