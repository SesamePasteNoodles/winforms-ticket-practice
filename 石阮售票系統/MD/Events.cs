using System;
using System.Collections.Generic;
using System.Text;
using static 石阮售票系統.MD.Enums;

namespace 石阮售票系統.Model
{
    public class Events
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public int ArtistId { get; set; }
        public int FieldsId { get; set; }
        public DateTime? SalesStartAt { get; set; }
        public DateTime? SalesEndAt { get; set; }
        public EventStatus Status { get; set; }
        public string Description { get; set; }
        public string ImageCover {  get; set; }
        public string ImageField {  get; set; }


        // --- 實用派補充 ---
        public string ArtistName { get; set; } // 顯示藝人名稱
        public string FieldName { get; set; }  // 顯示場地名稱
        public string City { get; set; }       // 顯示城市 (例如：台北市)
        public DateTime? FirstSessionDate { get; set; } // 第一場時間
        public DateTime? LastSessionDate { get; set; }  // 最後一場時間

        // 唯讀屬性：直接輸出 "yyyy/MM/dd (ddd) ~ yyyy/MM/dd (ddd)" 的格式
        public string DateRangeString
        {
            get
            {
                if (FirstSessionDate.HasValue && LastSessionDate.HasValue)
                {
                    // 指定 zh-TW 文化特性，確保 (ddd) 輸出為中文的 (一) ~ (日)
                    var culture = new System.Globalization.CultureInfo("zh-TW");
                    string start = FirstSessionDate.Value.ToString("yyyy/MM/dd (ddd)", culture);
                    string end = LastSessionDate.Value.ToString("yyyy/MM/dd (ddd)", culture);

                    // 如果只有一天，或起訖同一天，可以只顯示單日
                    return start == end ? start : $"{start} ~ {end}";
                }
                return "尚未公布日期";
            }
        }
    }
}
