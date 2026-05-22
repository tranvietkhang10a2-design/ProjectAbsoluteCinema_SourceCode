using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProjectAbsoluteCinema
{
    internal class RoomData
    {
        public int ID { set; get; }

        public string RoomName { set; get; }

        public int TotalRows { set; get; }

        public int SeatsPerRow { set; get; }

        public string Status { set; get; }

        public DateTime CreateDate { set; get; }
    }
}
