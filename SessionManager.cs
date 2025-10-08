using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SuperShopManagementSystem
{
    public static class SessionManager
    {
        public static int LoggedInUserID { get; set; }
        public static string LoggedInRole { get; set; }
        public static string LoggedInUsername { get; set; }
    }
}
