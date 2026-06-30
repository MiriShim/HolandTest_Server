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

namespace HolandTest
{
    /// <summary>
    /// Interaction logic for AdminPage.xaml
    /// </summary>
    public partial class AdminPage : Page
    {
        public AdminPage()
        {
            InitializeComponent();
        }

        private void ToUserSummaryPage(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new UserSummaryPage());// בנתיים עד שאחבר לשרת ולמסד נתונים ואז על פי השם זה יגיע לדף המתאים
            //UsersListBox.ItemsSource = App.AllResults;
        }
        //private void UsersListBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        //{
        //    // בדיקה שבאמת נבחר פריט ולא מדובר בביטול בחירה
        //    if (UsersListBox.SelectedItem is UserResult selectedUser)
        //    {
        //        // מעבר לדף הסיכום ושליחת פרטי המשתמש שנבחר
        //        NavigationService.Navigate(new UserSummaryPage(selectedUser));
        //    }
        //}
        private void Back_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new HomePage());
        }

        private void UsersListBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {

        }
    }
}
