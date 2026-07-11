using System;
using System.Collections.Generic;
using System.Text;
using static 石阮售票系統.MD.Enums;

namespace 石阮售票系統.Model
{
    public class Orders
    {
        public int Id { get; set; }
        public int UsersId { get; set; }
        public int SessionsId { get; set; }
        public DateTime OrderTime { get; set; }
        public int Amount { get; set; }
        public int TotalPrice { get; set; }
        public OrderStatus Status { get; set; }



        // --- 實用派補充 ---
        public string EventTitle { get; set; }     // 演唱會標題
        public DateTime SessionTime { get; set; }  // 比對場次時間
        public string StatusText => Status.ToString(); // 快速轉中文用
        public List<string> SeatsInfo { get; set; }
    }
}
