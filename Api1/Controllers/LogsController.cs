using Api1.Services;
using Microsoft.AspNetCore.Mvc;
using Api1.Models;
using Microsoft.AspNetCore.Authorization;

namespace Api1.Controllers
{
    [Authorize]
    [Route("logs")]
    [ApiController]
    public class LogsController : ControllerBase
    {
        private readonly LogsServices logsServices;


        public LogsController(LogsServices logsServices)
        {
            this.logsServices = logsServices;
        }

        [HttpGet("{id}")]
        public ActionResult<Logs> Get(int id)
        {
            var result = logsServices.Get(id);
            return Ok(result);
        }

        [HttpGet]
        public ActionResult<List<Logs>> GetList()
        {
            var result = logsServices.GetList();
            return Ok(result);
        }

        [HttpPost]
        public ActionResult<Logs> Create([FromBody] Logs logs)
        {
            var result = logsServices.Create(logs);
            return Ok(result);
        }

        [HttpPut("{id}")]
        public ActionResult<Logs> Update(int id, [FromBody] Logs logs)
        {
            logs.id = id;
            var result = logsServices.Update(logs);
            return Ok(result);
        }

        [HttpDelete("{id}")]
        public ActionResult<Logs> Delete(int id)
        {
            logsServices.Delete(id);
            return NoContent();
        }
    }
}
