using Podgotovka.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Podgotovka.Helpers
{
    internal class UserSession
    {
        public static Employees CurrentUser { get; set; }
        public static bool IsAuthenticated => CurrentUser != null;
    }
}
