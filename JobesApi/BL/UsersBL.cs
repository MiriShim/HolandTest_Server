using DTO;
using JobesApi.Common1;
using JobesApi.DAL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace JobesApi.BL
{
    public class UsersBL
    {
        public List<UsersDTO> GetAllUsers()
        {
            SimiEntities ctx = new SimiEntities();
            List<User> ListOFUsers = ctx.Users.ToList();

            var r = Common1.Converter.ConvertList<User,UsersDTO >(ListOFUsers);

            return r;
        }
        public List<UsersDTO> GetUsersPaged(int pageNumber, int pageSize)
        {
            SimiEntities ctx = new SimiEntities();
            return Common1.Converter.ConvertList<User, UsersDTO>(
                ctx.Users.OrderBy(u => u.UserId)//ממין מהגדול לקטן בUserId
                         .Skip((pageNumber - 1) * pageSize)//nמדלג על כל המשתמשים מהעמודים הקודמים
                         .Take(pageSize)
                         .ToList()
            );
        }

        public UsersDTO AddNewUser(UsersDTO user)
        {
            
            SimiEntities ctx = new SimiEntities();
            User UserEntity = Converter.ConvertByAutoMapper<UsersDTO, User>(user);
            ctx.Users.Add(UserEntity);
            ctx.SaveChanges();
            user.UserId = UserEntity.UserId;
            return user;
        }
       
        public UsersDTO GetUserByMailAndName(string email, string name)
        {
            User faundUser = new User();
            using (SimiEntities ctx = new SimiEntities())
            {
                faundUser = ctx.Users.FirstOrDefault(a => a.Email == email);
                if (faundUser != null)
                {
                    UsersDTO loggedInUser = Common1.Converter.ConvertByAutoMapper<User, UsersDTO>(faundUser);
                    return loggedInUser;

                }
            }

            return null;

        }


        public bool UpdateSatisfaction(int uid, int score)
        {
            using (SimiEntities ctx = new SimiEntities())
            {
                var user = ctx.Users.FirstOrDefault(u => u.UserId == uid);
                if (user != null)
                {
                    user.ScoreEnjoy = score; 
                    ctx.SaveChanges();
                    return true;
                }
                return false;
            }
        }
        public List<SatisfactionStatDTO> GetSatisfactionStatistics()
        {
            SimiEntities ctx = new SimiEntities();
            // 1. שולפים את המשתמשים שענו על הסקר (הנאה בין 1 ל-5)
            // 2. מקבצים אותם לפי רמת ההנאה
            // 3. סופרים כמה יש בכל קבוצה
            List<SatisfactionStatDTO> stats = ctx.Users
                .Where(u => u.ScoreEnjoy >= 1 && u.ScoreEnjoy <= 5)
                .GroupBy(u => u.ScoreEnjoy)
                .Select(group => new SatisfactionStatDTO
                {
                    EnjoyLevel = (int)group.Key,     // הקבוצה עצמה (למשל: נתנו ציון 4)
                    Count = group.Count()       // כמות האנשים בקבוצה הזו
                })
                .ToList();

            return stats;
        }

        public List<KeyValuePair<string, int>> GetPersonalityStats()
        {
            TalentsBL tBL = new TalentsBL();
            using (SimiEntities ctx = new SimiEntities())
            {
                var allUsers = ctx.Users.ToList();
                var stats = new Dictionary<string, int>();

                foreach (var user in allUsers)
                {
                    //  שמחזירה את הטיפוס הדומיננטי ביותר לכל משתמשTalentsBL כאן אנחנו קוראים לפונקציה ב
                    string dominantType = tBL.GetDominantTypeForUser(user.UserId);

                    if (stats.ContainsKey(dominantType))
                        stats[dominantType]++;
                    else
                        stats[dominantType] = 1;
                }
                return stats.ToList();
            }
        }

        public bool DeleteUser(int uid)
            {
            using (SimiEntities ctx = new SimiEntities())
            {
                // 1. איתור המשתמש
                var user = ctx.Users.FirstOrDefault(u => u.UserId == uid);
                if (user == null)
                {
                    return false; // המשתמש לא נמצא במערכת
                }

                try
                {
                    // 2. מחיקת כל התשובות המקושרות למשתמש לפני שמוחקים אותו!
                    // (החליפי את 'ctx.Answers' בשם המדויק של טבלת התשובות אצלך ב-Entity Framework)
                    var userAnswers = ctx.Answers.Where(a => a.UserId == uid).ToList();

                    if (userAnswers.Any())
                    {
                        ctx.Answers.RemoveRange(userAnswers); // מחיקה קבוצתית של כל התשובות שלו
                    }

                    // 3. רק לאחר שהתשובות נמחקו, אפשר למחוק בבטחה את המשתמש עצמו
                    ctx.Users.Remove(user);

                    // 4. שמירה אחת של כל השינויים יחד
                    ctx.SaveChanges();
                    return true;
                }
                catch (Exception ex)
                {
                    // הדפסת השגיאה הפנימית לחלון ה-Output ב-Visual Studio כדי לדעת אם יש טבלה נוספת שחוסמת
                    System.Diagnostics.Debug.WriteLine("שגיאת מחיקה: " + ex.Message);
                    if (ex.InnerException != null)
                    {
                        System.Diagnostics.Debug.WriteLine("שגיאה פנימית: " + ex.InnerException.Message);
                    }
                    throw;
                }
            }
        
    }

    }
}