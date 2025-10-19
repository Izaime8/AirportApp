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
    /// Логика взаимодействия для AuthPage.xaml
    /// </summary>
    public partial class AuthPage : Page
    {
        public AuthPage()
        {
            InitializeComponent();
        }

        void Login()
        {
            if (string.IsNullOrWhiteSpace(LoginTB.Text) || string.IsNullOrWhiteSpace(PasswordTB.Text))
            {
                MessageBox.Show("Введите логин и пароль");
                return;
            }

           
            Workers w = SalimgareevaAirportDBEntities.GetContext().Workers.Where(q => q.Login.Equals(LoginTB.Text) && q.Password.Equals(PasswordTB.Text)).FirstOrDefault();

            if (w != null)
            {
                if (w.PositionID == 6)
                {
                    Manager.MainFrame.Navigate(new FlightsPage());
                    return;
                }
                Manager.MainFrame.Navigate(new BuyTicketPage());
                return;
            }
            MessageBox.Show("Неверный логин или пароль");

        }

        private void LoginButton_Click(object sender, RoutedEventArgs e)
        {
            Login();
        }

       
        private void PasswordTB_PreviewKeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter)
            {
                Login();
            }
        }
    }
}
