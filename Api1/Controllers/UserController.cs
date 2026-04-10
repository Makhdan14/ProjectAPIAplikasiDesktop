using Api1.Services;
using Microsoft.AspNetCore.Mvc;
using Api1.Models;
using Microsoft.AspNetCore.Authorization;

namespace Api1.Controllers
{
    [Authorize]
    [Route("user")]
    [ApiController]
    public class UserController : ControllerBase
    {
        private readonly UserServices userServices;

        public UserController(UserServices userServices)
        {
            this.userServices = userServices;
        }

        [HttpGet("{id}")]
        public ActionResult<userss> Get(int id)
        {
            var result = userServices.Get(id);
            return Ok(result);
        }

        [HttpGet]
        public ActionResult<List<userss>> GetList()
        {
            var result = userServices.GetList();
            return Ok(result);
        }

        [HttpPost]
        public ActionResult<userss> Create([FromBody] userss user)
        {
            var result = userServices.Create(user);
            return Ok(result);
        }

        [HttpPut("{id}")]
        public ActionResult<userss> Update (int id, [FromBody] userss user)
        {
            user.id = id;
            var result = userServices.Update(user);
            return Ok(result);
        }

        [HttpDelete("{id}")]
        public ActionResult<userss> Delete(int id)
        {
            userServices.Delete(id);
            return NoContent();
        }
    }
}
