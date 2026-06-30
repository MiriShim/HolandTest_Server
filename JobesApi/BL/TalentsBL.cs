using JobesApi.DAL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace JobesApi.BL
{
    public class TalentsBL
    { 

     public int GetScorePerUserById(int tid,int uid)
      {
            SimiEntities ctx = new SimiEntities();
            var sumPerUser = ctx.Answers.Where(A=>A.UserId == uid);
            var amaunt = sumPerUser.Where(Q => Q.Question.TalentId == tid);
            var ScorePerUserById= amaunt.Sum(A => A.Score);
            return ScorePerUserById;

      }

       public string GetDominantTypeForUser(int userId)
        {
            int max = -1; // נתחיל ממינוס 1 כדי להבטיח שגם ציון 0 ייחשב
            string topTalentName = "ללא טאלנט דומיננטי"; // ערך ברירת מחדל בטוח

            using (SimiEntities ctx = new SimiEntities())
            {
                // נשלוף את כל הטאלנטים כדי לרוץ עליהם בצורה בטוחה
                var allTalents = ctx.Talents.ToList();

                foreach (var talent in allTalents)
                {
                    int currentScore = GetScorePerUserById(talent.TalentId, userId);

                    if (currentScore > max)
                    {
                        max = currentScore;
                        topTalentName = talent.TalentName;
                    }
                }
            }
            return topTalentName;
        }
    }
}