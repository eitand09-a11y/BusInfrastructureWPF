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
using System.IO;
using System.Text.Json;
using Service;
using EitanBusInfrastructure;
using System.Globalization;

namespace BusInfrastructureWPF.Pages
{
    public partial class AddRoutePage : Page
    {
        private double startLatitude;
        private double startLongitude;

        private double endLatitude;
        private double endLongitude;

        private bool startSelected = false;
        private bool endSelected = false;

        private BusService busService = new BusService();

        public AddRoutePage()
        {
            InitializeComponent();

            InitializeMap();

            LoadDays();
        }

        private async void InitializeMap()
        {
            try
            {
                await MapView.EnsureCoreWebView2Async();

                MapView.CoreWebView2.WebMessageReceived +=
                    CoreWebView2_WebMessageReceived;

                MapView.NavigationCompleted +=
                    MapView_NavigationCompleted;

                string mapPath = System.IO.Path.Combine(
                    AppDomain.CurrentDomain.BaseDirectory,
                    "Maps",
                    "Map.html");

                MapView.CoreWebView2.SetVirtualHostNameToFolderMapping(
    "busmap.local",
    System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Maps"),
    Microsoft.Web.WebView2.Core.CoreWebView2HostResourceAccessKind.Allow);

                MapView.CoreWebView2.Navigate("https://busmap.local/Map.html");
            }
            catch (Exception ex)
            {
                StatusText.Text = "לא ניתן לטעון את המפה: " + ex.Message;
            }
        }

        private async void MapView_NavigationCompleted(
            object sender,
            Microsoft.Web.WebView2.Core.CoreWebView2NavigationCompletedEventArgs e)
        {
            // מיקום העיר של המשתמש
            if (AppSession.CurrentUser != null &&
                AppSession.CurrentUser.City != null)
            {
                string coordinates =
                    AppSession.CurrentUser.City.Cordinates;

                if (!string.IsNullOrWhiteSpace(coordinates) &&
                    coordinates.Trim().Length == 12)
                {
                    string east = coordinates.Trim().Substring(0, 6);
                    string north = coordinates.Trim().Substring(6, 6);

                    if (int.TryParse(east, out int easting) &&
                        int.TryParse(north, out int northing))
                    {
                        await MapView.ExecuteScriptAsync(
                            $"setCityCenter({easting}, {northing});");
                    }
                }
            }
        }

        private async void StartPoint_Click(
            object sender, RoutedEventArgs e)
        {
            await MapView.ExecuteScriptAsync(
                "setSelectionMode('start');");

            StatusText.Text = "לחץ על המפה כדי לבחור נקודת התחלה";
        }

        private async void EndPoint_Click(
            object sender, RoutedEventArgs e)
        {
            await MapView.ExecuteScriptAsync(
                "setSelectionMode('end');");

            StatusText.Text = "לחץ על המפה כדי לבחור נקודת סיום";
        }

        private void CoreWebView2_WebMessageReceived(
            object sender,
            Microsoft.Web.WebView2.Core.CoreWebView2WebMessageReceivedEventArgs e)
        {
            string message = e.TryGetWebMessageAsString();

            using (JsonDocument document = JsonDocument.Parse(message))
            {
                JsonElement data = document.RootElement;

                string type = data.GetProperty("type").GetString();

                double latitude =
                    data.GetProperty("latitude").GetDouble();

                double longitude =
                    data.GetProperty("longitude").GetDouble();

                if (type == "start")
                {
                    startLatitude = latitude;
                    startLongitude = longitude;

                    startSelected = true;

                    StartCoordinatesText.Text =
                        $"נקודת התחלה: {latitude:F6}, {longitude:F6}";
                }
                else if (type == "end")
                {
                    endLatitude = latitude;
                    endLongitude = longitude;

                    endSelected = true;

                    EndCoordinatesText.Text =
                        $"נקודת סיום: {latitude:F6}, {longitude:F6}";
                }

                StatusText.Text = "";
            }
        }

        private async Task LoadDays()
        {
            try
            {
                DaysInWeekList days = await busService.GetAllDaysInWeek();

                DayListBox.ItemsSource = days;
            }
            catch (Exception ex)
            {
                StatusText.Text = "שגיאה בטעינת הימים: " + ex.Message;
            }
        }

        private async void AddRoute_Click(object sender, RoutedEventArgs e)
        {
            if (!startSelected || !endSelected)
            {
                StatusText.Text = "יש לבחור נקודת התחלה ונקודת סיום";
                return;
            }

            if (DayListBox.SelectedItems.Count == 0)
            {
                StatusText.Text = "יש לבחור לפחות יום אחד";
                return;
            }

            if (!TimeOnly.TryParse(ArrivalTimeTextBox.Text, out TimeOnly arrivalTime))
            {
                StatusText.Text = "יש להזין שעה תקינה";
                return;
            }

            if (AppSession.CurrentUser == null)
            {
                StatusText.Text = "לא נמצא משתמש מחובר";
                return;
            }

            try
            {
                int successCount = 0;
                int failCount = 0;

                foreach (DaysInWeek selectedDay in DayListBox.SelectedItems)
                {
                    Roads road = new Roads
                    {
                        Start_latitude = startLatitude.ToString(CultureInfo.InvariantCulture),
                        Start_longitude = startLongitude.ToString(CultureInfo.InvariantCulture),

                        End_latitude = endLatitude.ToString(CultureInfo.InvariantCulture),
                        End_longitude = endLongitude.ToString(CultureInfo.InvariantCulture),

                        Arrival_time = arrivalTime,

                        Day = selectedDay,

                        Profile_id = AppSession.CurrentUser
                    };

                    int result = await busService.InsertARoad(road);

                    if (result == 1)
                    {
                        successCount++;
                    }
                    else
                    {
                        failCount++;
                    }
                }

                if (failCount == 0)
                {
                    MessageBox.Show(
                        $"נוספו בהצלחה {successCount} מסלולים!",
                        "הצלחה",
                        MessageBoxButton.OK,
                        MessageBoxImage.Information);

                    NavigationService?.GoBack();
                }
                else
                {
                    StatusText.Text =
                        $"נוספו {successCount} מסלולים, אך {failCount} נכשלו.";
                }
            }
            catch (Exception ex)
            {
                StatusText.Text = "שגיאה בשמירת המסלולים: " + ex.Message;
            }
        }
    }
}
