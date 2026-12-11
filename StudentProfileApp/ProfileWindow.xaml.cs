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
using System.Windows.Shapes;

namespace StudentProfileApp
{
    public partial class ProfileWindow : Window
    {
        private readonly string _username;


        public ProfileWindow(string username)
        {
            InitializeComponent();
            _username = username;
        }


        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            tbWelcome.Text = $"Welcome, {_username}!";
            tbStatus.Text = $"Logged in at {DateTime.Now:T}";
        }


        private void btnLogout_Click(object sender, RoutedEventArgs e)
        {
            var result = MessageBox.Show("Are you sure you want to log out?",
                                         "Confirm Logout",
                                         MessageBoxButton.YesNo,
                                         MessageBoxImage.Question);
            if (result == MessageBoxResult.Yes)
            {
                new MainWindow().Show();
                Close();
            }
            else
            {
                tbStatus.Text = "Logout cancelled";
            }
        }
    }
}