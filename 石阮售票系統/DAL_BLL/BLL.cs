using System;
using System.Collections.Generic;
using System.Text;
using 石阮售票系統.Model;
using 石阮售票系統.SQL;
using static 石阮售票系統.MD.Enums;

namespace 石阮售票系統.DAL_BLL
{
    public class BLL
    {
        DAL dal = new DAL();
        public bool SignUpProcess(string name, string phone, string email, DateTime birthday, string account, string password, out string message)
        {
            message = "";
            // 執行資料庫檢查
            var existingPhone = dal.UniquePhone(phone);
            var existingEmail = dal.UniqueEmail(email);
            var existingAccount = dal.UniqueAccount(account);

            if (existingPhone == null && existingEmail == null && existingAccount == null)
            {
                dal.AddNewMember(name, phone, email, birthday, account, password);
                message = "註冊成功！";
                LoginProcess(account, password, out message);
                return true;
            }
            else
            {
                if (existingPhone != null) message += "該手機號碼已註冊\n";
                if (existingEmail != null) message += "該Email已註冊\n";
                if (existingAccount != null) message += "該帳號已註冊\n";
                return false;
            }
        }


        public bool LoginProcess(string account, string password, out string message) //登入
        {
            message = "";
            var user = dal.GetMemberByAccount(account, password);

            // 1. 檢查帳密是否存在
            if (user == null)
            {
                message = "帳號或密碼錯誤！";
                return false;
            }

            // 2. 檢查黑名單
            if (user.IsBlacklist)
            {
                message = "該帳戶已被封鎖，請聯絡管理員！";
                return false;
            }

            // 3. 登入成功處理
            LoginSession.userID = user.Id;
            LoginSession.userName = user.FullName;
            LoginSession.isAdmin = user.IsAdmin;
            message = "登入成功！";
            return true;
        }

        public bool CreateOrderProcess(Orders order, List<int> sessionSeatIds, out string message)
        {
            message = "";
            try
            {
                DAL dal = new DAL();
                int orderId = dal.CreateOrderAndLockSeats(order, sessionSeatIds);

                if (orderId > 0)
                {
                    order.Id = orderId; // 將資料庫產生的 Id 賦值回實體
                    message = "訂單建立成功，座位已鎖定。";
                    return true;
                }
                else
                {
                    message = "很抱歉，您選擇的座位已被其他人搶先一步！";
                    return false;
                }
            }
            catch (Exception ex)
            {
                message = "系統發生錯誤：" + ex.Message;
                return false;
            }
        }

        public bool CancelOrderProcess(int orderId, List<int> sessionSeatIds, out string message)
        {
            message = "";
            try
            {
                DAL dal = new DAL();
                // 將訂單設為已取消 (2)，座位設為可售 (0)
                dal.UpdateOrderAndSeatStatus(orderId, (int)OrderStatus.Cancelled, sessionSeatIds, (int)SeatStatus.Available);
                message = "訂單已取消，座位已釋放。";
                return true;
            }
            catch (Exception ex)
            {
                message = "取消訂單失敗：" + ex.Message;
                return false;
            }
        }

        public bool PayOrderProcess(int orderId, List<int> sessionSeatIds, out string message)
        {
            message = "";
            try
            {
                DAL dal = new DAL();
                // 將訂單設為已付款 (1)，座位設為已售出 (2)
                dal.UpdateOrderAndSeatStatus(orderId, (int)OrderStatus.Paid, sessionSeatIds, (int)SeatStatus.Sold);
                message = "付款成功，座位已轉為售出。";
                return true;
            }
            catch (Exception ex)
            {
                message = "付款狀態更新失敗：" + ex.Message;
                return false;
            }
        }
    }
}
