using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;
using System.Configuration;

namespace SmartMed
{
    internal class SessionManager
    {
        public static int CurrentUserId { get; set; }
        public static string UserRole { get; set; }
        public static string UserEmail { get; set; }
    }
}