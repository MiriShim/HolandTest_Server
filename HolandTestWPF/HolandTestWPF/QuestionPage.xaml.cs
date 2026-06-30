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
    /// Interaction logic for QuestionPage.xaml
    /// </summary>
    public partial class QuestionPage : Page
    {
        private int currentQuestionIndex = 0;
        // רשימת דמה של שאלות
        private List<string> questions = new List<string>
        {
            "אני אוהב לפרק ולתקן מכשירים.",
            "אני נהנה לעזור לאנשים בפתרון בעיות אישיות.",
            "אני מעדיף עבודה מסודרת עם נהלים ברורים."
            // כאן תוסיף את כל השאלות שלך...
        };

        // שמירת תשובות
        private Dictionary<int, int> userAnswers = new Dictionary<int, int>();

       
        public QuestionPage()
        {
            InitializeComponent();
            LoadQuestion();
        }
        private void LoadQuestion()
        {
            QuestionNumberText.Text = $"שאלה {currentQuestionIndex + 1} מתוך {questions.Count}";
            QuestionText.Text = questions[currentQuestionIndex];
        }

        private void Answer_Click(object sender, RoutedEventArgs e)
        {
            // שמירת התשובה לפי ה-Tag של הכפתור
            Button btn = sender as Button;
            //btn. Background=new SolidColorBrush(Colors.Green);//צריך למצוא דרך שיראו שהמשתמש לחץ על הכפתור
            int score = int.Parse(btn.Tag.ToString());

            userAnswers[currentQuestionIndex] = score;
            
           
           
        }

        private void Back_Click(object sender, RoutedEventArgs e)
        {
            if (currentQuestionIndex > 0)
            {
                currentQuestionIndex--;
                LoadQuestion();
            }
        }

        private void Next_Click(object sender, RoutedEventArgs e)
        {// מעבר לשאלה הבאה

            if (currentQuestionIndex < questions.Count - 1)
            {
                currentQuestionIndex++;
                LoadQuestion();
            }
            else
            {
                // סיום שאלון - מעבר לדף פרטים אישיים
                NavigationService.Navigate(new UserDetailsPage(userAnswers));
            }

        }
    }
}
