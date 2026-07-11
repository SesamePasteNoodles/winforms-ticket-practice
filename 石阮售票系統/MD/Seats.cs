using System;
using System.Collections.Generic;
using System.Text;

namespace 石阮售票系統.Model
{
    public class Seats
    {
        public int Id { get; set; }
        public int FieldsId { get; set; }
        public int CategoriesId { get; set; }
        public string RowNumber { get; set; }
        public int SeatNumber { get; set; }
    }
}
