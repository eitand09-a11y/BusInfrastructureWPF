using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EitanBusInfrastructure;

namespace BusInfrastructureWPF
{
    public static class AppSession
    {
        public static Profile CurrentUser { get; set; }

        public static bool IsRepresentative { get; set; }

        //if (AppSession.IsRepresentative)
        //{
        //    // המשתמש הוא נציג עיר
        //}

        //Cities city = AppSession.CurrentUser.City;
    }
}
