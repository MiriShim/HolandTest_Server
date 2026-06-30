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
    /// Interaction logic for ResultsPage.xaml
    /// </summary>
    public partial class ResultsPage : Page
    {
        public ResultsPage()
        {
            InitializeComponent();
            List<TypeResult> results = new List<TypeResult>
            {
                new TypeResult { Name = "חקרני", Score = 85 },
                new TypeResult { Name = "אומנותי", Score = 70 },
                new TypeResult { Name = "יזמי", Score = 60 },
                new TypeResult { Name = "ביצועי", Score = 45 },
                new TypeResult { Name = "חברותי", Score = 30 },
                new TypeResult { Name = "מנהלתי", Score = 20 }
            };
         
            // מיון לפי אחוזים מגבוה לנמוך
            TypesList.ItemsSource = results.OrderByDescending(x => x.Score).ToList();
        }
   
        private void JobDetails_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("כאן יופיע מידע מורחב על המקצוע: תנאי שכר, דרישות לימודים ועוד.", "פרטי מקצוע");
        //צריך לשנות לפרטים אמיתיים
        }
        //private void WhyNotEnjoy_Click(object sender, RoutedEventArgs e) { NavigationService.Navigate(new WhyNotEnjoyPage());  /*NavigationService.Navigate(new WhyNotEnjoyPage(_currentUserResults))*/ }//אני אשנה את זה למיורק כשיהיה לי את צד השרת בסמינר

        //private void Exit_Click (object sender, RoutedEventArgs e) {
        //    Application.Current.Shutdown();
        //}

        private void Feedback_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("תודה על המשוב!");
        }

        private void WhyNotEnjoy_Click(object sender, RoutedEventArgs e)
        {
            // וודאי שיש לך דף כזה שנקרא WhyNotEnjoyPage
            NavigationService.Navigate(new WhyNotEnjoyPage());
        }
        private void Exit_Click(object sender, RoutedEventArgs e)
        {
            Application.Current.Shutdown();
        }
    }
}
