using System;
using System.Collections.Generic;
using System.Text;

namespace 石阮售票系統.MD
{
    public class Snapshots
    {
        public string EventTitle { get; set; }
        public string FieldName { get; set; }
        public DateTime SessionTime { get; set; }
        public string CategoryName { get; set; }
        public string RowNumber { get; set; }
        public int Price { get; set; }
        public int SessionId {  get; set; }

        // 存放該排的所有座位明細
        public List<SessionSeatDetail> SelectedSeats { get; set; }
    }
}
