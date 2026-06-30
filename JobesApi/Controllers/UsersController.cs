using DTO;
using JobesApi.BL;
using JobesApi.DAL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;

namespace JobesApi.Controllers
{
    public class UsersController : ApiController
    {
        // GET: api/Questions 
        public IEnumerable<string> Get()
        {
            return new string[] { "value1", "value2" };
        }

        // GET: api/Questions/5
        public string Get(int id)
        {
            return "value";
        }
        [HttpGet]
        [Route("api/users/GetAllusers")]

        public List<DTO.UsersDTO> GetAllUsers()
        {
            BL.UsersBL userBL = new BL.UsersBL();
            return userBL.GetAllUsers();

        }

        [HttpGet]
        [Route("api/Users/GetUsersPaged/{page}/{size}")]
        public List<UsersDTO> GetUsersPaged(int page, int size)
        {
            UsersBL userBL = new UsersBL();
            return userBL.GetUsersPaged(page, size);
        }

        [HttpGet]
        [Route("api/Users/GetUserByMailAndName/{email}/{name}")]
        public UsersDTO GetUserByMailAndName(string email, string name)
        {
            UsersBL userBL = new UsersBL();
            return userBL.GetUserByMailAndName(email, name);
        }

        [HttpGet]
        [Route("api/users/GetUser")]
        public DTO.UsersDTO GetUser()
        {
            return new UsersDTO();

        }

        [HttpGet]
        [Route("api/users/GetSatisfactionStats")]
        public List<SatisfactionStatDTO> GetSatisfactionStats()
        {
            UsersBL userBL = new UsersBL();
            return userBL.GetSatisfactionStatistics();
        }
        [HttpGet]
        [Route("api/users/GetPersonalityStats")]
        public List<KeyValuePair<string, int>> GetPersonalityStats()
        {
            UsersBL userBL =new UsersBL();
            return userBL.GetPersonalityStats();
        }

        // POST: api/Questions
        public void Post([FromBody] string value)
        {
        }
        [HttpPost]
        [Route("Api/Users/AddUser")]
        public UsersDTO AddUser([FromBody] UsersDTO newUser)
        {
            BL.UsersBL bl = new BL.UsersBL();
            return bl.AddNewUser(newUser);
        }
       
        // PUT: api/Questions/5
        public void Put(int id, [FromBody] string value)
        {
        }
        [HttpPut] // השתמשי ב-Put לעדכון נתון קיים
        [Route("api/Users/UpdateSatisfaction/{uid}/{score}")]
        public IHttpActionResult UpdateSatisfaction(int uid, int score)
        {
            UsersBL userBL = new UsersBL();
            if (userBL.UpdateSatisfaction(uid, score))
                return Ok();
            return NotFound();
        }



        // DELETE: api/Questions/5
        public void Delete(int id)
        {
        }
        [HttpDelete]
        [Route("api/Users/DeleteUser/{uid}")]
        public  IHttpActionResult DeleteUser(int uid)
        {
            UsersBL userBL = new UsersBL();

            // קריאה לפונקציה שכתבנו ב-BL
            if (userBL.DeleteUser(uid))
            {
                return Ok("המשתמש נמחק בהצלחה."); // מחזיר קוד 200 (הצלחה)
            }

            return NotFound(); // מחזיר קוד 404 אם המשתמש לא נמצא
        }
    }
}
