using System;
using System.Collections.Generic;
using System.Text;
using static 石阮售票系統.MD.Enums;

namespace 石阮售票系統.Model
{
    public class SessionsSeats
    {
        public int Id { get; set; }
        public int SessionsId { get; set; }
        public int SeatsId { get; set; }
        public SeatStatus Status { get; set; }


        // --- 實用派補充 ---
        public string RowNumber { get; set; }    // 排號 (如：A排)
        public int SeatNumber { get; set; }       // 號碼 (如：5號)
        public string CategoryName { get; set; } // 區域名稱 (如：搖滾區)
        public int Price { get; set; }           // 該場次該區域的價格
    }
}
