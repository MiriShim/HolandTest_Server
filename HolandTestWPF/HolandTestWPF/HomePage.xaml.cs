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
    /// Interaction logic for HomePage.xaml
    /// </summary>
    public partial class HomePage : Page
    {
        public HomePage()
        {
            InitializeComponent();
        }

        private void StartTest_Click(object sender, RoutedEventArgs e)
        {
            //Page QuestionPage=new Page();
            NavigationService.Navigate(new QuestionPage());
        }

        private void AdminButton_Click(object sender, RoutedEventArgs e)
        {
            // ב-WPF אין InputBox מובנה כמו ב-VB, אז נשתמש בפתרון פשוט לצורך הדוגמה
            // אפשר ליצור חלון קטן נפרד לסיסמה, אבל הנה בדיקה בסיסית:
            string password = Microsoft.VisualBasic.Interaction.InputBox("אנא הכנס סיסמת מנהל:", "כניסת מנהל", "");

            if (password == "0548583700") // הסיסמה שבחרת
            {
                NavigationService.Navigate(new AdminPage());
            }
              else if (!string.IsNullOrEmpty(password))
            {
                MessageBox.Show("סיסמה שגויה!", "שגיאה", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void LoadOldResults_Click(object sender, RoutedEventArgs e)
        {//באמת צריך לעשות כאן שלפי שם משתמש
         //הוא ידע ללכת לדף התוצאות הקודמות
         //ואם שם המשתמש לא קיים המשתמש יקבל הודעה שהשם לא קיים במערכת
            NavigationService.Navigate(new LoginPage());
        }
    }
}
