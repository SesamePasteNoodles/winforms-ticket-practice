using System;
using System.Collections.Generic;
using System.Text;

namespace 石阮售票系統.Model
{
    public class Users
    {
        public int Id { get; set; }
        public string Account { get; set; }
        public string Password { get; set; }
        public string Email { get; set; }
        public string FullName { get; set; }
        public DateTime Birthday { get; set; }
        public string Cellphone { get; set; }
        public bool IsBlacklist { get; set; }
        public bool IsAdmin { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
