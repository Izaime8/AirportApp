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

namespace AirportApp
{
    /// <summary>
    /// Логика взаимодействия для FlightsPage.xaml
    /// </summary>
    public partial class FlightsPage : Page
    {
        public FlightsPage()
        {
            InitializeComponent();

            UpdateFlights();
            AirlanesCB.SelectedIndex = 0;
            AirlanesCB.Items.Add("Все");
            foreach (Airlines a in SalimgareevaAirportDBEntities.GetContext().Airlines.OrderBy(a => a.Name))
                AirlanesCB.Items.Add(a.Name);

            UpdateFlights();
        }

        void UpdateFlights()
        {
            var currentFlights = SalimgareevaAirportDBEntities.GetContext().FlightsSchedule.ToList();
            if (DepartureDate.SelectedDate != null)
                currentFlights = currentFlights.Where(f => f.DepartureDateTime.Date == DepartureDate.SelectedDate).ToList();

            currentFlights = currentFlights.Where(f => f.Routes.DeparturePlace.ToLower().Contains(DepartureCityTB.Text.ToLower())).ToList();
            currentFlights = currentFlights.Where(f => f.Routes.ArrivalPlace.ToLower().Contains(ArrivalCityTB.Text.ToLower())).ToList();

            if ((bool)NoTransferCB.IsChecked)
                currentFlights = currentFlights.Where(f => f.Routes.TransferPoint == null).ToList();

            if (AirlanesCB.SelectedIndex != 0)
            {
                currentFlights = currentFlights.Where(f => f.Airlines.Name.Equals(AirlanesCB.SelectedItem)).ToList();
            }

            currentFlights = currentFlights.Where(f => f.PlaneID.ToLower().Contains(PlaneTB.Text.ToLower())).ToList();


            FlightsListView.ItemsSource = currentFlights;

        }


        private void DepartureDate_SelectedDateChanged(object sender, SelectionChangedEventArgs e)
        {
            UpdateFlights();
        }


        private void NoTransferCB_Click(object sender, RoutedEventArgs e)
        {
            UpdateFlights();
        }


        private void DepartureCityTB_TextChanged(object sender, TextChangedEventArgs e)
        {
            UpdateFlights();
        }

        private void ArrivalCityTB_TextChanged(object sender, TextChangedEventArgs e)
        {
            UpdateFlights();
        }

        private void AirlanesCB_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            UpdateFlights();
        }

        private void PlaneTB_TextChanged(object sender, TextChangedEventArgs e)
        {
            UpdateFlights();
        }
















        private void EditButton_Click(object sender, RoutedEventArgs e)
        {

        }

        private void AddButton_Click(object sender, RoutedEventArgs e)
        {

        }

        private void DeleteButton_Click(object sender, RoutedEventArgs e)
        {

        }

       
    }
}
