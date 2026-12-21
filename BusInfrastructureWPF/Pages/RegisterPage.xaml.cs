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
using System.Linq;
using Service;
using EitanBusInfrastructure;
using System.ComponentModel;

namespace BusInfrastructureWPF.Pages
{
    public partial class RegisterPage : Page
    {
        ICollectionView citiesView;

        BusService busService = new BusService();

        public RegisterPage()
        {
            InitializeComponent();
            Loaded += Page_Loaded;
        }

        private async void Page_Loaded(object sender, RoutedEventArgs e)
        {
            try
            {
                CitiesList cities = await busService.GetAllCities();

                citiesView = CollectionViewSource.GetDefaultView(cities);

                citiesView.Filter = CityFilter;

                CityComboBox.ItemsSource = citiesView;
            }
            catch (Exception)
            {
                ErrorText.Text = "לא ניתן לטעון את רשימת הערים";
            }
        }

        private bool CityFilter(object item) // פעולת סינון
        {
            if (item is Cities city)
            {
                string search = CitySearchTextBox.Text.Trim();

                return city.City_name.IndexOf(
                    search,
                    StringComparison.OrdinalIgnoreCase) >= 0;
            }

            return false;
        }

        private void CitySearchTextBox_TextChanged( // פעולת חיפוש
            object sender, TextChangedEventArgs e)
        {
            if (citiesView != null)
            {
                citiesView.Refresh();
            }
        }

        private async void Register_Click(object sender, RoutedEventArgs e)
        {
            string firstName = FirstNameTextBox.Text.Trim();
            string lastName = LastNameTextBox.Text.Trim();
            string phone = PhoneTextBox.Text.Trim();
            string email = EmailTextBox.Text.Trim();
            string pass = PasswordBox.Password;
            string confirmPass = ConfirmPasswordBox.Password;

            ErrorText.Text = "";

            // בדיקת שדות ריקים
            if (firstName == "" || lastName == "" ||
                phone == "" || email == "" ||
                pass == "" || confirmPass == "" ||
                CityComboBox.SelectedItem == null)
            {
                ErrorText.Text = "יש למלא את כל השדות";
                return;
            }

            // בדיקת אימייל
            if (!email.Contains("@") || !email.Contains("."))
            {
                ErrorText.Text = "כתובת האימייל אינה תקינה";
                return;
            }

            // בדיקת סיסמה
            if (pass != confirmPass)
            {
                ErrorText.Text = "הסיסמאות אינן תואמות";
                return;
            }

            RegisterButton.IsEnabled = false;
            RegisterButton.Content = "נרשם...";

            try
            {
                // בדיקה אם האימייל כבר קיים
                ProfileList profiles = await busService.GetAllProfiles();

                CityRepresentativeList representatives =
                    await busService.GetAllCityRepresentatives();

                bool emailExists =
                    profiles.Any(p => p.Email == email) ||
                    representatives.Any(p => p.Email == email);

                if (emailExists)
                {
                    ErrorText.Text = "כתובת האימייל כבר קיימת במערכת";
                    return;
                }

                // יצירת משתמש חדש
                Profile profile = new Profile
                {
                    First_name = firstName,
                    Last_name = lastName,
                    Phone_number = phone,
                    Email = email,
                    Pass = pass,
                    Is_active = true,
                    City = CityComboBox.SelectedItem as Cities
                };

                // הכנסת המשתמש למסד הנתונים
                int result = await busService.InsertAProfile(profile);

                if (result == 1)
                {
                    MessageBox.Show(
                        "ההרשמה בוצעה בהצלחה! עכשיו אפשר להתחבר.",
                        "הרשמה",
                        MessageBoxButton.OK,
                        MessageBoxImage.Information);

                    NavigationService.Navigate(new LoginPage());
                }
                else
                {
                    ErrorText.Text = "ההרשמה נכשלה, נסה שוב";
                }
            }
            catch (Exception)
            {
                ErrorText.Text =
                    "לא ניתן להתחבר לשרת. בדוק שה-API פועל.";
            }
            finally
            {
                RegisterButton.IsEnabled = true;
                RegisterButton.Content = "יצירת חשבון";
            }
        }

        private void Login_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new LoginPage());
        }
    }
}

