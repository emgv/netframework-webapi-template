using NetFrameworkWebAPI.Application.Dtos;
using NetFrameworkWebAPI.Application.Services;
using System.Collections.Generic;
using System.Net;
using System.Net.Http;
using System.Web.Http;

namespace NetFrameworkWebAPI.Controllers
{
    [RoutePrefix("api/foo")]
    public class FooController : ApiController
    {
        private readonly TestService _testService;

        public FooController(TestService testService)
        {
            _testService = testService;
        }

        [HttpPost]
        [Route("move-by-serialnumber")]
        public IHttpActionResult MoveBySerialNumber([FromBody] FooDto fooDto)
        {
            if (string.IsNullOrWhiteSpace(fooDto.Bar)
                || string.IsNullOrWhiteSpace(fooDto.Zoo))
            {
                return ResponseMessage(Request.CreateResponse(
                    HttpStatusCode.BadRequest,
                    new {
                        Message = "Incorrect Bar or Zoo",
                        Err = true
                    }));
            }

            _testService.Test();

            return Ok(new { Message = "Success operation", Err = false });
        }

        [Route]
        public IEnumerable<string> Get()
        {
            return new string[] { "value1", "value2" };
        }

        // GET api/values/5
        public string Get(int id)
        {
            return "value";
        }

        // POST api/values
        public void Post([FromBody] string value)
        {
        }

        // PUT api/values/5
        public void Put(int id, [FromBody] string value)
        {
        }

        // DELETE api/values/5
        public void Delete(int id)
        {
        }
    }
}
