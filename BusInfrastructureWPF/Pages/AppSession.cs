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


        // דוגמאות לשימוש במחלקה
        //if (AppSession.IsRepresentative)
        //{
        //    // המשתמש הוא נציג עיר
        //}

        //Cities city = AppSession.CurrentUser.City;

        //AppSession.CurrentUser.First_name
        //AppSession.CurrentUser.Last_name
        //AppSession.CurrentUser.City.City_name
    }
}
