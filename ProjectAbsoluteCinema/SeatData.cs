using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProjectAbsoluteCinema
{
    internal class SeatData
    {
        public int ID { set; get; }

        public int RoomID { set; get; }

        public string SeatName { set; get; }

        public string Status { set; get; }

        public DateTime CreateDate { set; get; }
    }
}
