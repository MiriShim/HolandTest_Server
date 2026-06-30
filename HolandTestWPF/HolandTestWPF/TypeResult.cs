using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HolandTest
{
    public class TypeResult
    {
       
        public string Name { get; set; }
        public int Score { get; set; }
        public string ScoreString => $"{Score}%"; 
    }
    }

    // משמש לשמירת כל נתוני המשתמש (פרטים אישיים + תוצאות)
    public class UserResult//serverכאן נחבר בין התוצאות למשתמש ב
{  
        //public string FullName { get; set; }
        //public string Age { get; set; }
        //public string Email { get; set; }
        //public string Gender { get; set; }
        //public string Phone { get; set; }

        // תוצאות לפי טיפוסים
        //public List<HolandTest.TypeResult> Scores { get; set; } = new List<HolandTest.TypeResult>();

    //    public string Feedback { get; set; }
}


