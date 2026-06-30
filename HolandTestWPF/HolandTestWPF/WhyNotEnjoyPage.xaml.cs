using Microsoft.VisualBasic.ApplicationServices;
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
    /// Interaction logic for WhyNotEnjoyPage.xaml
    /// </summary>
    public partial class WhyNotEnjoyPage : Page
    {
        //private UserResult _currentUser;
        public WhyNotEnjoyPage()
        {
            InitializeComponent();
            //_currentUser = user;

        }
        //private void JobsComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        //{
        //    // בדיקה שנבחרה עבודה
        //    if (JobsComboBox.SelectedItem is JobProfile selectedJob)
        //    {
        //        // 1. מציאת הטיפוס החזק ביותר של המשתמש
        //        // (מניחים שיש רשימת Scores ב-UserResult כמו שהגדרנו קודם)
        //        var topUserType = _currentUser.Scores.OrderByDescending(s => s.Score).First();

        //        // 2. ביצוע הניתוח
        //        string reason = AnalyzeMismatch(topUserType.Name, selectedJob.HollandType);

        //        // 3. הצגת התוצאה
        //        AnalysisText.Text = reason;
        //        AnswerBorder.Visibility = Visibility.Visible;
        //    }
        //}

        //// פונקציה שמחזירה הסבר טקסטואלי לפי ההתנגשות
        //private string AnalyzeMismatch(string userType, string jobType)
        //{
        //    // אם העבודה מתאימה לטיפוס (אותו סוג)
        //    if (userType == jobType)
        //    {
        //        return "דווקא נראה שהעבודה הזו מתאימה לאופי שלך. ייתכן שהסיבה לחוסר ההנאה הייתה קשורה לסביבת העבודה הספציפית, למנהל, או לשכר, ולא למהות התפקיד עצמו.";
        //    }

        //    // לוגיקה של ניגודים (דוגמאות נבחרות)

        //    // 1. המשתמש אומנותי (Artistic)
        //    if (userType == "אומנותי")
        //    {
        //        if (jobType == "Conventional") // עבודה מנהלתית
        //            return "אתה טיפוס יצירתי הזקוק לחופש פעולה ולביטוי עצמי. עבודה זו מאופיינת בנהלים נוקשים, חזרתיות וסדר קבוע, מה שגרם לך להרגיש חנוק ומשועמם.";
        //        if (jobType == "Realistic") // עבודה ביצועית
        //            return "אתה מחפש משמעות ורגש, בעוד שעבודה זו היא טכנית ופיזית מאוד, ולעתים חסרה את המרכיב הרגשי והאסתטי שחשוב לך.";
        //    }

        //    // 2. המשתמש חברותי (Social)
        //    if (userType == "חברותי")
        //    {
        //        if (jobType == "Realistic" || jobType == "Investigative")
        //            return "החוזקה שלך היא באינטראקציה עם אנשים ועזרה לזולת. בעבודה זו, הדגש הוא על מכשירים, נתונים או עבודה עצמאית, מה שגרם לך להרגיש בדידות וחוסר סיפוק.";
        //    }

        //    // 3. המשתמש יזמי (Enterprising)
        //    if (userType == "יזמי")
        //    {
        //        if (jobType == "Investigative" || jobType == "Conventional")
        //            return "אתה מונע מהישגים, תחרותיות והובלה. עבודה זו דורשת סבלנות, מחקר מעמיק או עבודה פקידותית שקטה, ולא סיפקה לך את הריגוש והשליטה שאתה מחפש.";
        //    }

        //    // 4. המשתמש חקרני (Investigative)
        //    if (userType == "חקרני")
        //    {
        //        if (jobType == "Enterprising" || jobType == "Social")
        //            return "אתה מעדיף לפתור בעיות לוגיות בצורה אנליטית ועצמאית. עבודה זו דרשה ממך המון אינטראקציה רגשית או יכולת שכנוע אגרסיבית, דברים שגוזלים ממך אנרגיה.";
        //    }

        //    // ברירת מחדל אם לא מצאנו התאמה ספציפית
        //    return $"הפרופיל האישיותי שלך הוא '{userType}', בעוד שהעבודה שבחרת מתאימה לטיפוס '{TranslateType(jobType)}'. הפער הזה בין הצורך הטבעי שלך לבין דרישות התפקיד הוא ככל הנראה הגורם לחוסר ההנאה.";
        //}

        //// עזר לתרגום שמות הטיפוסים באנגלית לעברית לתצוגה
        //private string TranslateType(string englishType)
        //{
        //    switch (englishType)
        //    {
        //        case "Conventional": return "מנהלתי";
        //        case "Investigative": return "חקרני";
        //        case "Enterprising": return "יזמי";
        //        case "Social": return "חברותי";
        //        case "Realistic": return "ביצועי";
        //        case "Artistic": return "אומנותי";
        //        default: return englishType;
        //    }
        //}

        private void Back_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.GoBack();
        }
    }
        
    
}
