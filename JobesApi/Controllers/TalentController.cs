using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;

namespace JobesApi.Controllers
{
    public class TalentController : ApiController
    {
        // GET: api/Talent
        public IEnumerable<string> Get()
        {
            return new string[] { "value1", "value2" };
        }

        // GET: api/Talent/5
        public string Get(int id)
        {
            return "value";
        }
        [HttpGet]
        [Route("api/Talent/GetScorePerUserById/{tid}/{uid}")]

        public int GetScorePerUserById(int tid, int uid)
        {
            BL.TalentsBL talntBL = new BL.TalentsBL();
            return talntBL.GetScorePerUserById(tid, uid);
        }

        // POST: api/Talent
        public void Post([FromBody]string value)
        {
        }
 
        
        // PUT: api/Talent/5
        public void Put(int id, [FromBody]string value)
        {
        }

        // DELETE: api/Talent/5
        public void Delete(int id)
        {
        }
    }
}
