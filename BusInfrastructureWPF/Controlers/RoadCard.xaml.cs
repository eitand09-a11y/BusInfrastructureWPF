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

namespace BusInfrastructureWPF.Controls
{
    public partial class RoadCard : UserControl
    {
        private Roads road;

        public event Action<int> DeleteRequested;

        public int RoadId
        {
            get { return road.Id; }
        }

        public RoadCard()
        {
            InitializeComponent();
        }

        public void SetRoad(Roads r)
        {
            road = r;
            DataContext = road;
        }

        private void Delete_Click(object sender, RoutedEventArgs e)
        {
            if (road != null)
            {
                DeleteRequested?.Invoke(road.Id);
            }
        }
    }
}