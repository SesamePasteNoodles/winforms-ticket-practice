using Dapper;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Text;
using 石阮售票系統.MD;
using 石阮售票系統.Model;
using static System.ComponentModel.Design.ObjectSelectorEditor;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;
using static 石阮售票系統.MD.Enums;

namespace 石阮售票系統.SQL
{
    public class DAL
    {
        private string connectionString = "";


        public void DBStringBuilder()
        {
            SqlConnectionStringBuilder scsb = new SqlConnectionStringBuilder();
            scsb.DataSource = @".";
            scsb.InitialCatalog = "石阮售票系統";
            scsb.TrustServerCertificate = true;
            scsb.IntegratedSecurity = true;
            connectionString = scsb.ConnectionString;
        }

        public void AddNewMember(string name, string phone, string email, DateTime birthday, string account, string password)
        {
            DBStringBuilder();
            using (var conn = new SqlConnection(connectionString))
            {
                string sql = "INSERT INTO [Users] (account, password, email, full_name, birthday, cellphone) values (@account, @password, @email, @full_name, @birthday, @cellphone)";
                conn.Execute(sql, new { account, password, email, full_name = name, birthday, cellphone = phone });
            }
        }
        public Users UniquePhone(string phone)
        {
            DBStringBuilder();
            using (var conn = new SqlConnection(connectionString))
            {
                string sql = "SELECT TOP(1) * FROM Users WHERE cellphone = @phone";
                return conn.QueryFirstOrDefault(sql, new { phone });
            }
        }
        public Users UniqueEmail(string email)
        {
            DBStringBuilder();
            using (var conn = new SqlConnection(connectionString))
            {
                string sql = "SELECT TOP(1) * FROM Users WHERE email = @email";
                return conn.QueryFirstOrDefault(sql, new { email });
            }
        }
        public Users UniqueAccount(string account)
        {
            DBStringBuilder();
            using (var conn = new SqlConnection(connectionString))
            {
                string sql = "SELECT TOP(1) * FROM Users WHERE account = @account";
                return conn.QueryFirstOrDefault(sql, new { account });
            }
        }

        public Users GetMemberByAccount(string account, string password)
        {
            DBStringBuilder();
            using (var conn = new SqlConnection(connectionString))
            {
                string sql = @"SELECT id, account, password, email, 
                      full_name AS FullName, 
                      is_admin AS IsAdmin, 
                      is_blacklist AS IsBlacklist 
                      FROM Users WHERE account = @account AND password = @password";

                return conn.QueryFirstOrDefault<Users>(sql, new { account, password });
            }
        } // 登入

        public Users GetMyProfile(int userID)
        {
            DBStringBuilder();
            using (var conn = new SqlConnection(connectionString))
            {
                string sql = @"select id, account, email, cellphone, birthday, full_name AS FullName From Users WHERE id = @id";
                return conn.QueryFirstOrDefault<Users>(sql, new { id = userID });
            }
        } // 會員資料

        public List<Events> GetAllEventsWithDateRange()
        {
            DBStringBuilder();
            List<Events> eventList = new List<Events>();

            string query = @"
                SELECT 
                    e.id AS Id, 
                    e.title AS Title, 
                    e.artist_id AS ArtistId, 
                    e.fields_id AS FieldsId, 
                    e.sales_start_at AS SalesStartAt, 
                    e.sales_end_at AS SalesEndAt, 
                    e.status AS Status, 
                    e.description AS Description,
                    e.image_cover AS ImageCover,
                    e.image_field AS ImageField,
                    a.name AS ArtistName, 
                    f.name AS FieldName, 
                    f.city AS City,
                    MIN(s.datetime) AS FirstSessionDate,
                    MAX(s.datetime) AS LastSessionDate
                FROM [Events] e
                INNER JOIN [Artists] a ON e.artist_id = a.id
                INNER JOIN [Fields] f ON e.fields_id = f.id
                LEFT JOIN [Sessions] s ON e.id = s.events_id
                GROUP BY 
                    e.id, e.title, e.artist_id, e.fields_id, e.sales_start_at, 
                    e.sales_end_at, e.status, e.description, e.image_cover, e.image_field, a.name, f.name, f.city";

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    conn.Open();
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            Events ev = new Events
                            {
                                Id = Convert.ToInt32(reader["Id"]),
                                Title = reader["Title"].ToString(),
                                ArtistId = Convert.ToInt32(reader["ArtistId"]),
                                FieldsId = Convert.ToInt32(reader["FieldsId"]),

                                // 處理可能為 NULL 的欄位
                                SalesStartAt = reader["SalesStartAt"] != DBNull.Value ? Convert.ToDateTime(reader["SalesStartAt"]) : (DateTime?)null,
                                SalesEndAt = reader["SalesEndAt"] != DBNull.Value ? Convert.ToDateTime(reader["SalesEndAt"]) : (DateTime?)null,
                                Status = (EventStatus)Convert.ToInt32(reader["Status"]),
                                Description = reader["Description"].ToString(),
                                ImageCover = reader["ImageCover"].ToString(),
                                ImageField = reader["ImageField"].ToString(),
                                ArtistName = reader["ArtistName"].ToString(),
                                FieldName = reader["FieldName"].ToString(),
                                City = reader["City"].ToString(),

                                // 處理 MIN 和 MAX 產生的起訖時間
                                FirstSessionDate = reader["FirstSessionDate"] != DBNull.Value ? Convert.ToDateTime(reader["FirstSessionDate"]) : (DateTime?)null,
                                LastSessionDate = reader["LastSessionDate"] != DBNull.Value ? Convert.ToDateTime(reader["LastSessionDate"]) : (DateTime?)null
                            };

                            eventList.Add(ev);
                        }
                    }
                }
            }
            return eventList;
        } // 取得活動清單(帶日期區間)
        

        public List<SessionsDisplay> GetSessionsByEventId(Events selectedEvent)
        {
            DBStringBuilder();
            List<SessionsDisplay> list_SessionsDisplay = new List<SessionsDisplay>();

            string sql = @"
            SELECT 
                s.id AS SessionId,
                s.datetime AS SessionTime,
                e.title AS EventTitle,
                e.description AS EventDescription,
                f.name AS FieldName,
                e.sales_start_at AS SalesStartAt,
                e.sales_end_at AS SalesEndAt,
                e.image_cover AS ImageCover,
                e.image_field AS ImageField,
                (SELECT COUNT(*) FROM Session_Seats ss WHERE ss.sessions_id = s.id AND ss.status = 0) AS AvailableSeats
            FROM Sessions s
            INNER JOIN Events e ON s.events_id = e.id
            INNER JOIN Fields f ON e.fields_id = f.id
            WHERE e.id = @EventId
            ORDER BY s.datetime ASC";

            using (SqlConnection conn = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@EventId", selectedEvent.Id);
                conn.Open();
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        list_SessionsDisplay.Add(new SessionsDisplay
                        {
                            SessionId = (int)reader["SessionId"],
                            SessionTime = (DateTime)reader["SessionTime"],
                            EventTitle = reader["EventTitle"].ToString(),
                            EventDescription = reader["EventDescription"].ToString(),
                            FieldName = reader["FieldName"].ToString(),
                            SalesStartAt = reader["SalesStartAt"] != DBNull.Value ? (DateTime?)reader["SalesStartAt"] : null,
                            SalesEndAt = reader["SalesEndAt"] != DBNull.Value ? (DateTime?)reader["SalesEndAt"] : null,
                            AvailableSeats = (int)reader["AvailableSeats"],
                            ImageCover = reader["ImageCover"].ToString(),
                            ImageField = reader["ImageField"].ToString()
                        });
                    }
                }

                return list_SessionsDisplay;
            }
        } // 取得場次清單

        public List<SessionSeatDetail> GetSessionSeats(int sessionId)
        {
            DBStringBuilder();
            using (var conn = new SqlConnection(connectionString))
            {
                // 取得該場次的所有座位，並包含區域、排數、號碼、價格與當前狀態
                string sql = @"
            SELECT 
                ss.id AS SessionSeatId,
                s.id AS SeatId,
                c.name AS CategoryName,
                sp.price AS Price,
                s.row_number AS RowNumber,
                s.seat_number AS SeatNumber,
                ss.status AS Status
            FROM Session_Seats ss
            INNER JOIN Seats s ON ss.seats_id = s.id
            INNER JOIN SeatCategories c ON s.categories_id = c.id
            INNER JOIN Sessions_Price sp ON sp.sessions_id = ss.sessions_id AND sp.seatcategories_id = c.id
            WHERE ss.sessions_id = @sessionId
            ORDER BY c.name, s.row_number, s.seat_number";

                return conn.Query<SessionSeatDetail>(sql, new { sessionId }).ToList();
            }
        } // 取得場次座位明細

        public int CreateOrderAndLockSeats(Orders order, List<int> sessionSeatIds)
        {
            DBStringBuilder();
            using (var conn = new SqlConnection(connectionString))
            {
                conn.Open();
                using (var transaction = conn.BeginTransaction())
                {
                    try
                    {
                        // 1. 寫入訂單，取得自動生成的 OrderId
                        string insertOrderSql = @"
            INSERT INTO [Orders] (users_id, sessions_id, order_time, amount, total_price, status)
            OUTPUT INSERTED.id
            VALUES (@UsersId, @SessionsId, @OrderTime, @Amount, @TotalPrice, @Status);";

                        int newOrderId = conn.QuerySingle<int>(insertOrderSql, order, transaction);

                        // 2. 更新座位狀態為鎖定 (1)
                        string updateSeatSql = @"
            UPDATE Session_Seats
            SET status = 1 
            WHERE id IN @Ids AND status = 0;";

                        int rowsAffected = conn.Execute(updateSeatSql, new { Ids = sessionSeatIds }, transaction);

                        if (rowsAffected < sessionSeatIds.Count)
                        {
                            transaction.Rollback();
                            return -1; // 鎖定失敗
                        }

                        // 3. 立即寫入 Tickets 產生票券快照
                        string insertTicketSql = @"
            INSERT INTO [Tickets] (orders_id, sessions_id, seats_id, purchased_price, seat_category_snapshot)
            SELECT 
                @OrderId, 
                ss.sessions_id, 
                ss.seats_id,
                sp.price,
                sc.name
            FROM Session_Seats ss
            INNER JOIN Seats s ON ss.seats_id = s.id
            INNER JOIN SeatCategories sc ON s.categories_id = sc.id
            INNER JOIN Sessions_Price sp ON sp.sessions_id = ss.sessions_id AND sp.seatcategories_id = sc.id
            WHERE ss.id IN @Ids;";

                        conn.Execute(insertTicketSql, new { OrderId = newOrderId, Ids = sessionSeatIds }, transaction);

                        transaction.Commit();
                        return newOrderId;
                    }
                    catch (Exception)
                    {
                        transaction.Rollback();
                        throw;
                    }
                }
            }
        }

        public void UpdateOrderAndSeatStatus(int orderId, int orderStatus, List<int> sessionSeatIds, int seatStatus)
        {
            DBStringBuilder();
            using (var conn = new SqlConnection(connectionString))
            {
                conn.Open();
                using (var transaction = conn.BeginTransaction())
                {
                    try
                    {
                        // 1. 更新訂單狀態
                        string updateOrderSql = "UPDATE [Orders] SET status = @OrderStatus WHERE id = @OrderId;";
                        conn.Execute(updateOrderSql, new { OrderStatus = orderStatus, OrderId = orderId }, transaction);

                        // 2. 更新座位狀態
                        if (sessionSeatIds != null && sessionSeatIds.Count > 0)
                        {
                            string updateSeatSql = "UPDATE Session_Seats SET status = @SeatStatus WHERE id IN @Ids;";
                            conn.Execute(updateSeatSql, new { SeatStatus = seatStatus, Ids = sessionSeatIds }, transaction);
                        }

                        transaction.Commit();
                    }
                    catch (Exception)
                    {
                        transaction.Rollback();
                        throw;
                    }
                }
            }
        }

        public List<OrderDisplay> GetMemberOrdersWithSeats(int userId)
        {
            DBStringBuilder();
            using (var conn = new SqlConnection(connectionString))
            {
                string sql = @"
    SELECT 
        o.id AS OrderId,
        o.order_time AS OrderTime,
        e.title AS EventTitle,
        s.datetime AS SessionTime,
        o.total_price AS TotalPrice,
        o.status AS Status,
        -- 使用 Tickets 表的快照欄位來顯示區域
        t.seat_category_snapshot + ' 第' + st.row_number + '排 ' + CAST(st.seat_number AS VARCHAR) + '號' AS SeatInfo
    FROM Orders o
    INNER JOIN Sessions s ON o.sessions_id = s.id
    INNER JOIN Events e ON s.events_id = e.id
    LEFT JOIN Tickets t ON o.id = t.orders_id
    LEFT JOIN Seats st ON t.seats_id = st.id
    WHERE o.users_id = @UserId
    ORDER BY o.order_time DESC";

                var rawData = conn.Query(sql, new { UserId = userId }).ToList();

                var result = rawData.GroupBy(r => r.OrderId).Select(g => new OrderDisplay
                {
                    OrderId = g.Key,
                    OrderTime = g.First().OrderTime,
                    EventTitle = g.First().EventTitle,
                    SessionTime = g.First().SessionTime,
                    TotalPrice = g.First().TotalPrice,
                    Status = g.First().Status,
                    SeatDetails = g.Where(x => x.SeatInfo != null)
                                   .Select(x => (string)x.SeatInfo)
                                   .ToList()
                }).ToList();

                return result;
            }
        }

        public List<Ticket> GetMemberTickets(int userId)
        {
            DBStringBuilder();
            using (var conn = new SqlConnection(connectionString))
            {
                string sql = @"
    SELECT 
        t.id AS Id,
        t.orders_id AS OrdersId,
        t.sessions_id AS SessionsId,
        t.seats_id AS SeatsId,
        t.qr_token AS QrToken,
        t.is_used AS IsUsed,
        t.used_at AS UsedAt,
        t.purchased_price AS PurchasedPrice,
        t.seat_category_snapshot AS SeatCategorySnapshot,
        e.title AS EventTitle,
        s.datetime AS SessionTime
    FROM Tickets t
    INNER JOIN Orders o ON t.orders_id = o.id
    INNER JOIN Sessions s ON t.sessions_id = s.id
    INNER JOIN Events e ON s.events_id = e.id
    WHERE o.users_id = @UserId AND o.status = 1
    ORDER BY s.datetime ASC";

                return conn.Query<Ticket>(sql, new { UserId = userId }).ToList();
            }
        }
    }
}

