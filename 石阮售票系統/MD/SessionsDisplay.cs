using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;

namespace 石阮售票系統.MD
{
    public class SessionsDisplay
    {
        public int SessionId { get; set; }
        public DateTime SessionTime { get; set; }
        public string EventTitle { get; set; }
        public string FieldName { get; set; }
        public DateTime? SalesStartAt { get; set; }
        public DateTime? SalesEndAt { get; set; }
        public int AvailableSeats { get; set; }
        public string EventDescription {  get; set; }
        public string ImageCover { get; set; }
        public string ImageField { get; set; }
    }
}