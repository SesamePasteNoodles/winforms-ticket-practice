using System;
using System.Collections.Generic;
using System.Text;

namespace 石阮售票系統.Model
{
    public class SessionPrice
    {
        public int Id { get; set; }
        public int SessionsId { get; set; }
        public int SeatCategoriesId { get; set; }
        public int Price { get; set; }
    }
}
