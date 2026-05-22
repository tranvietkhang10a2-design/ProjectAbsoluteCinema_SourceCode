using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProjectAbsoluteCinema
{
    internal class SuatChieuData
    {
        public int MovieId { get; set; }
        public int RoomId { get; set; }
        public DateTime ShowDate { get; set; }
        public TimeSpan StartTime { get; set; }
        public TimeSpan EndTime { get; set; }
        public decimal Price { get; set; }
        public int Duration { get; set; }
    }
}
