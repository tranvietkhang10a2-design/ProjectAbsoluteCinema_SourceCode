using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProjectAbsoluteCinema
{
    public class FoodOrderItem
    {
        public FoodData Food { get; set; }
        public int Quantity { get; set; } = 0;

        public decimal TotalPrice => Food.Price * Quantity;
    }
}
