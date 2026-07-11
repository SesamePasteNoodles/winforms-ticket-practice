using System;
using System.Collections.Generic;
using System.Text;

namespace 石阮售票系統.MD
{
    public class SessionSeatDetail
    {
        public int SessionSeatId { get; set; }
        public int SeatId { get; set; }
        public string CategoryName { get; set; }
        public int Price { get; set; }
        public string RowNumber { get; set; }
        public int SeatNumber { get; set; }
        public int Status { get; set; } // 0: 可售, 1: 已售/鎖定...
    }
}
