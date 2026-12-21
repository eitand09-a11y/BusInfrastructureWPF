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
using System;
using Service;
using EitanBusInfrastructure;

namespace BusInfrastructureWPF.Pages
{
    public partial class LoginPage : Page
    {
        BusService busService = new BusService();

        public LoginPage()
        {
            InitializeComponent();
        }


        private async void Login_Click(object sender, RoutedEventArgs e)
        {
            string email = EmailTextBox.Text.Trim();
            string pass = PasswordBox.Password;

            ErrorText.Text = "";

            if (email == "" || pass == "")
            {
                ErrorText.Text = "יש למלא אימייל וסיסמה";
                return;
            }

            LoginButton.IsEnabled = false;
            LoginButton.Content = "מתחבר...";

            try
            {
                CityRepresentativeList cityRepresentatives =
                    await busService.GetAllCityRepresentatives();

                CityRepresentative representative =
                    cityRepresentatives.Find(x =>
                        x.Email == email &&
                        x.Pass == pass &&
                        x.Is_active);

                if (representative != null)
                {
                    AppSession.CurrentUser = representative;
                    AppSession.IsRepresentative = true;

                    MessageBox.Show(
                        "התחברת בהצלחה כנציג עיר!",
                        "התחברות",
                        MessageBoxButton.OK,
                        MessageBoxImage.Information);

                    // בהמשך נעבור לעמוד נציג העיר
                }
                else
                {
                    ProfileList profiles = await busService.GetAllProfiles();

                    Profile profile = profiles.Find(x =>
                        x.Email == email &&
                        x.Pass == pass &&
                        x.Is_active);

                    if (profile != null)
                    {
                        AppSession.CurrentUser = profile;
                        AppSession.IsRepresentative = false;

                        MessageBox.Show(
                            "התחברת בהצלחה!",
                            "התחברות",
                            MessageBoxButton.OK,
                            MessageBoxImage.Information);

                        // בהמשך נעבור לעמוד משתמש רגיל
                    }
                    else
                    {
                        ErrorText.Text = "האימייל או הסיסמה אינם נכונים";
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorText.Text =
                    "לא ניתן להתחבר לשרת. בדוק שה-API פועל.";

                // לצורך DEBUG
                Console.WriteLine(ex.Message);
            }
            finally
            {
                LoginButton.IsEnabled = true;
                LoginButton.Content = "התחברות";
            }
        }

        private void Register_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new RegisterPage());
        }

        private void Back_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.GoBack();
        }
    }
}
