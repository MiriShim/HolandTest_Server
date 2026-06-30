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
    /// Interaction logic for UserDetailsPage.xaml
    /// </summary>
    public partial class UserDetailsPage : Page
    {
        public UserDetailsPage(Dictionary<int, int> userAnswers)
        {
            InitializeComponent();
        }

        private void ShowResults_Click(object sender, RoutedEventArgs e)
        {
            //Page ResultsPage=new Page();
            NavigationService.Navigate(new ResultsPage());
        }

        private void SaveDetails_Click(object sender, RoutedEventArgs e)
        {
            
        }
    }
}
