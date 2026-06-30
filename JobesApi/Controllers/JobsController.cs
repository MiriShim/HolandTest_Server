using DTO;
using JobesApi.BL; // ודאי שזה ה-Namespace של שכבת הלוגיקה שלך
using JobesApi.DAL;
using System;
using System.Collections.Generic;
using System.Web.Http;
/*using JobesApi.Models; // ודאי שזה ה-Namespace של המודלים של*/
namespace JobesApi.Controllers
{
    
    public class JobesController : ApiController
    {
       
       
        // 1. GET: שליפת כל המקצועות
        [HttpGet]
        [Route("api/Jobes/GetAllJobes")]
        public List<JobesDTO> GetAllJobes()
        {
            try
            {
               JobesBL jobes = new JobesBL();
              return  jobes.GetAllJobes();
            }
            catch (Exception ex)
            {
                return null;//צריך למצוא מה להחזיר שיהיה יותר נכון
            }
        }
        [HttpGet]
        [Route("api/Jobes/GetRadarData/{uid}/{jobId}")]
        public RadarData GetRadarData(int uid, int jobId)
        {
            // פשוט יוצרים מופע של ה-BL וקוראים לפונקציה
            JobesBL jobBL = new JobesBL();

            // הפונקציה מחזירה ישירות את האובייקט RadarData
            // השרת ידע לבד להמיר אותו ל-JSON בדרך לקליינט
            return jobBL.GetRadarData(uid, jobId);
        }

        // 2. GET: שליפת 3 המקצועות המתאימים ביותר (מה שביקשת קודם)
        //[HttpGet]
        //[Route("GetTopMatches/{uid}")]
        //public IHttpActionResult GetTopMatches(int uid)
        //{
        //    try
        //    {
        //        var matches = _bl.GetTopMatchesForUser(uid);
        //        return Ok(matches);
        //    }
        //    catch (Exception ex)
        //    {
        //        return InternalServerError(ex);
        //    }
        //}
        [HttpGet]
        [Route("api/Jobes/GetTopMatches/{uid}")]
        public List<MatchedJobDTO> GetTopMatches(int uid)
        {
            BL.JobesBL jobBL = new BL.JobesBL();
            return jobBL.GetTopMatchesForUser(uid);
        }
        // 3. POST: הוספת מקצוע חדש (דוגמה לפעולת כתיבה)
        //[HttpPost]
        //[Route("Add")]
        //public IHttpActionResult AddJob([FromBody] Jobe newJob)
        //{
        //    if (newJob == null) return BadRequest("Invalid data");
        //    // כאן קוראים ל-BL לשמירה ב-DB
        //    return Ok("Job added successfully");
        //}
    }
}