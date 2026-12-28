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
using EitanBusInfrastructure;
using Service;
using BusInfrastructureWPF.Controls;

namespace BusInfrastructureWPF.Pages
{
    public partial class MyRoutesPage : Page
    {
        private BusService busService = new BusService();

        public MyRoutesPage()
        {
            InitializeComponent();
        }

        private async void Page_Loaded(object sender, RoutedEventArgs e)
        {
            await LoadMyRoutes();
        }

        private async Task LoadMyRoutes()
        {
            try
            {
                RoutesPanel.Children.Clear();

                if (AppSession.CurrentUser == null)
                {
                    EmptyText.Text = "לא נמצא משתמש מחובר";
                    EmptyText.Visibility = Visibility.Visible;
                    return;
                }

                RoadsList roads = await busService.GetAllRoads();

                // סינון לפי מזהה המשתמש המחובר
                var myRoads = roads.Where(r => r.Profile_id != null &&
                                r.Profile_id.Id == AppSession.CurrentUser.Id).ToList();

                if (myRoads.Count == 0)
                {
                    EmptyText.Text = "עדיין לא הוספת מסלולים";
                    EmptyText.Visibility = Visibility.Visible;
                    return;
                }

                EmptyText.Visibility = Visibility.Collapsed;

                foreach (Roads road in myRoads)
                {
                    RoadCard card = new RoadCard();

                    card.SetRoad(road);

                    card.DeleteRequested += DeleteRoute;

                    RoutesPanel.Children.Add(card);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "שגיאה בטעינת המסלולים: " + ex.Message,
                    "שגיאה",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
        }

        private async void DeleteRoute(int roadId)
        {
            MessageBoxResult answer = MessageBox.Show(
                "האם אתה בטוח שברצונך למחוק את המסלול?",
                "מחיקת מסלול",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question);

            if (answer != MessageBoxResult.Yes)
                return;

            try
            {
                int result = await busService.DeleteARoad(roadId);

                if (result == 1)
                {
                    MessageBox.Show(
                        "המסלול נמחק בהצלחה",
                        "הצלחה",
                        MessageBoxButton.OK,
                        MessageBoxImage.Information);

                    await LoadMyRoutes();
                }
                else
                {
                    MessageBox.Show("מחיקת המסלול נכשלה");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "שגיאה במחיקת המסלול: " + ex.Message);
            }
        }
    }
}
