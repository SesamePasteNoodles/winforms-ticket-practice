using System;
using System.Collections.Generic;
using System.Text;

namespace 石阮售票系統.Model
{
    public class Ticket
    {
        public int Id { get; set; }
        public int OrdersId { get; set; }
        public int SessionsId { get; set; }
        public int SeatsId { get; set; }
        public Guid QrToken { get; set; } 
        public bool IsUsed { get; set; }
        public DateTime? UsedAt { get; set; } 
        public int PurchasedPrice { get; set; }
        public string SeatCategorySnapshot { get; set; }


        // --- 實用派補充 ---
        public string EventTitle { get; set; }   // 演唱會標題
        public DateTime SessionTime { get; set; } // 場次時間
        public string FullSeatInfo => $"{SeatCategorySnapshot}"; // 直接用快照顯示座位
    }
}
