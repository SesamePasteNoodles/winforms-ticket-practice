using System;
using System.Collections.Generic;
using System.Text;

namespace 石阮售票系統.Model
{
    public static class LoginSession
    {
        private static int _userID = -1;
        public static int userID
        {
            get => _userID;
            set
            {
                _userID = (value <= 0) ? -1 : value;
            }
        }
        public static string userName { get; set; } = "訪客";
        public static bool isAdmin { get; set; } = false;

        public static bool isLoggedIn
        {
            get
            {
                return userID != -1;
            }
        }
        public static bool isBlacklist {  get; set; } = false;


        public static void Logout()
        {
            userID = -1;
            userName = "";
            isAdmin = false;
        }

    }
}
