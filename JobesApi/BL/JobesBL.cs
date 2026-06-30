using DTO;
using JobesApi.DAL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.Entity;



namespace JobesApi.BL
{
    public class JobesBL
    {
        public List<JobesDTO> GetAllJobes()
        {
            try
            {

                SimiEntities ctx = new SimiEntities();
                List<Jobe> ListOFJobes = ctx.Jobes.ToList();

                var r = Common1.Converter.ConvertList<Jobe, JobesDTO>(ListOFJobes);

                return r;

            }
            catch (Exception)
            {

               return null;
            } 
        }
        public List<MatchedJobDTO> GetTopMatchesForUser(int uid)
        {
            SimiEntities ctx = new SimiEntities();

            // 1. שליפת ציוני המשתמש הגולמיים (לפי מה שבנינו קודם)
            var userScores = ctx.Answers
                .Where(a => a.UserId == uid)
                .GroupBy(a => a.Question.TalentId)
                .Select(g => new { TalentId = g.Key, UserScore = g.Sum(a => (int?)a.Score) ?? 0 })
                .ToList();

            // 2. שליפת כל המקצועות והדרישות שלהם
          
            var allJobs = ctx.Jobes.Include(j => j.JobeToTalents).ToList();
            var matchResults = new List<MatchedJobDTO>();

            foreach (var job in allJobs)
            {
                double totalJobRequirement = 0;
                double userMatchPoints = 0;

                foreach (var req in job.JobeToTalents)
                {
                    // כמה המקצוע דורש מהטיפוס הזה (למשל 80%)
                    double requirementWeight = req.Persent ?? 0;
                    totalJobRequirement += requirementWeight;

                    // כמה למשתמש יש בטיפוס הזה (נרמל ל-0 עד 100)
                    var userTalentScore = userScores.FirstOrDefault(s => s.TalentId == req.TalentId);
                    double normalizedUserScore = userTalentScore != null ? (userTalentScore.UserScore / 25.0) * 100 : 0;

                    //חישוב התאמה יחסית: אנחנו לוקחים את הציון של המשתמש ביחס לדרישה
                    // אם העבודה דורשת 80% אבל למשתמש יש 90%, אני סופר רק 80% - כי מעבר לדרישה לא נותן נקודות
                    userMatchPoints += (Math.Min(normalizedUserScore, requirementWeight));
                }
                //ציון סופי - אני מחלק את מספר הנקודות שהמשתמש השיג בסכום הכולל של העבודה הנדרשת, מכפיל ב-100, ומקבל אחוז תאימות
                double finalScore = totalJobRequirement > 0 ? (userMatchPoints / totalJobRequirement) * 100 : 0;

                //אורז את שם העבודה, המזהה, התיאור וציון התאימות לאובייקט מסודר ומוסיף אותו לרשימת התוצאות
                matchResults.Add(new MatchedJobDTO
                {
                    JobId = job.JobeId,
                    JobName = job.JobeName,
                    Information = job.Information,
                    CompatibilityScore = Math.Round(finalScore, 2)
                });
            }

            // 3. החזרת 3 המקצועות המובילים
            return matchResults.OrderByDescending(j => j.CompatibilityScore).Take(3).ToList();
        }
        public RadarData GetRadarData(int userId, int jobId)
        {
            using (SimiEntities ctx = new SimiEntities())
            {
                // 1. הגדרת הסדר הקבוע של הטיפוסים (לפי ה-IDs שלהם)
                var talentIds = new List<int> { 1, 2, 3, 4, 5, 6 };//צריך לבדוק שזה באמת סדר הטיפוסים

                // 2. שליפת ציוני המשתמש
                var userScoresRaw = ctx.Answers
                    .Where(a => a.UserId == userId)
                    .GroupBy(a => a.Question.TalentId)
                    .ToDictionary(g => g.Key, g => g.Sum(a => (int?)a.Score) ?? 0);

                // 3. שליפת דרישות המקצוע
                var jobReqsRaw = ctx.JobeToTalents
                    .Where(jt => jt.JobeId == jobId)
                    .ToDictionary(jt => jt.TalentId, jt => (double)(jt.Persent ?? 0));

                // 4. בניית הרשימות לפי הסדר הקבוע
                var data = new RadarData
                {
                    UserScores = talentIds.Select(id =>
                        userScoresRaw.ContainsKey(id) ? (userScoresRaw[id] / 25.0) * 100 : 0).ToList(),

                    JobRequirements = talentIds.Select(id =>
                        jobReqsRaw.ContainsKey(id) ? jobReqsRaw[id] : 0).ToList()
                };

                return data;
            }
        }
    }
}
