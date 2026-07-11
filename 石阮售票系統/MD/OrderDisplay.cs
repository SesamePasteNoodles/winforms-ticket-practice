using System;
using System.Collections.Generic;
using System.Text;

namespace 石阮售票系統.MD
{
    public class OrderDisplay
    {
        public int OrderId { get; set; }
        public DateTime OrderTime { get; set; }
        public string EventTitle { get; set; }
        public DateTime SessionTime { get; set; }
        public int TotalPrice { get; set; }
        public int Status { get; set; } // 0: 待付款, 1: 已付款, 2: 已取消

        // 存放該筆訂單所有的座位字串 (例如: "特區 第1排 5號")
        public List<string> SeatDetails { get; set; } = new List<string>();

        // 狀態轉中文
        public string StatusText
        {
            get
            {
                switch (Status)
                {
                    case 0: return "待付款";
                    case 1: return "已付款";
                    case 2: return "已取消";
                    case 3: return "退款中";
                    case 4: return "已退款";
                    default: return "未知狀態";
                }
            }
        }
    }
}
