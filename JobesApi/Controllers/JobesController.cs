using DTO;
using JobesApi.BL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Helpers;
using System.Web.Http;
using System.Xml.Linq;

namespace JobesApi.Controllers
{
    public class JobesController : ApiController
    {
        // GET: api/Jobes
        public IEnumerable<string> Get()
        {
            return new string[] { "value1", "value2" };
        }

        // GET: api/Jobes/5
        public string Get(int id)
        {
            return "value";
        }
        [HttpGet]
        [Route("api/Jobes/GetAllJobes")]
        public List<JobesDTO> GetAllJobes()
        {
            JobesBL jobeBL = new JobesBL();
            return jobeBL.GetAllJobes();
        }

        // POST: api/Jobes
        public void Post([FromBody]string value)
        {
        }

        // PUT: api/Jobes/5
        public void Put(int id, [FromBody]string value)
        {
        }

        // DELETE: api/Jobes/5
        public void Delete(int id)
        {
        }
    }
}
