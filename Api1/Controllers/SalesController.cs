using Api1.Services;
using Microsoft.AspNetCore.Mvc;
using Api1.Models;
using Microsoft.AspNetCore.Authorization;

namespace Api1.Controllers
{
    [Authorize]
    [Route("sales")]
    [ApiController]
    public class SalesController : ControllerBase
    {
        private readonly SalesServices salesServices;


        public SalesController(SalesServices salesServices)
        {
            this.salesServices = salesServices;
        }

        [HttpGet("{id}")]
        public ActionResult<Sales> Get(int id)
        {
            var result = salesServices.Get(id);
            return Ok(result);
        }

        [HttpGet]
        public ActionResult<List<Sales>> GetList()
        {
            var result = salesServices.GetList();
            return Ok(result);
        }

        [HttpPost]
        public ActionResult<Sales> Create([FromBody] Sales sales)
        {
            var result = salesServices.Create(sales);
            return Ok(result);
        }

        [HttpPut("{id}")]
        public ActionResult<Sales> Update(int id, [FromBody] Sales sales)
        {
            sales.id = id;
            var result = salesServices.Update(sales);
            return Ok(result);
        }

        [HttpDelete("{id}")]
        public ActionResult<Sales> Delete(int id)
        {
            salesServices.Delete(id);
            return NoContent();
        }
    }
}
