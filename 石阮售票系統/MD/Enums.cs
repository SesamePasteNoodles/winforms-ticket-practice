using System;
using System.Collections.Generic;
using System.Text;

namespace 石阮售票系統.MD
{
    public class Enums
    {
        // Events 表的狀態
        public enum EventStatus : byte
        {
            Draft = 0,      // 審核中/草稿
            Published = 1,  // 已發佈
            OnSale = 2,     // 售票中
            SoldOut = 3,    // 已售罄
            Closed = 4      // 已結束/已下架
        }

        // Session_Seats 表的狀態 (預設0, 可視需求擴充，如 0: 空位, 1: 鎖定中, 2: 已售出)
        public enum SeatStatus : int
        {
            Available = 0,
            Locked = 1,
            Sold = 2
        }

        // Orders 表的狀態
        public enum OrderStatus : int
        {
            PendingPayment = 0, // 待付款
            Paid = 1,           // 已付款
            Cancelled = 2,      // 已取消
            Refunding = 3,      // 退款中
            Refunded = 4        // 已退款
        }

    }
}
