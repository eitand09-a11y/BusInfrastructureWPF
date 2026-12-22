using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace BusInfrastructureWPF.Pages
{
    public partial class UserHomePage : Page
    {
        public UserHomePage()
        {
            InitializeComponent();

            // הצגת שם המשתמש
            WelcomeText.Text =
                "שלום " + AppSession.CurrentUser.First_name + "!";

            // בדיקה אם המשתמש הוא נציג עיר
            if (AppSession.IsRepresentative)
            {
                UserTypeText.Text =
                    "נציג עיריית " + AppSession.CurrentUser.City.City_name;

                CityControlButton.Visibility = Visibility.Visible;
            }
            else
            {
                UserTypeText.Text = "ברוכים הבאים למערכת תשתיות התחבורה";
            }
        }

        private void AddRoute_Click(object sender, RoutedEventArgs e)
        {
            //NavigationService.Navigate(new AddRoutePage());
        }

        private void MyRoutes_Click(object sender, RoutedEventArgs e)
        {
            //NavigationService.Navigate(new MyRoutesPage());
        }

        private void CityControl_Click(object sender, RoutedEventArgs e)
        {
            //NavigationService.Navigate(new CityControlPage());
        }

        private void Logout_Click(object sender, RoutedEventArgs e)
        {
            AppSession.CurrentUser = null;
            AppSession.IsRepresentative = false;

            NavigationService.Navigate(new LoginPage());
        }
    }
}

