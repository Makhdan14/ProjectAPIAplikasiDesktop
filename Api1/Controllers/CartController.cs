using Api1.Services;
using Microsoft.AspNetCore.Mvc;
using Api1.Models;
using Microsoft.AspNetCore.Authorization;

namespace Api1.Controllers
{
    [Authorize]
    [Route("cart")]
    [ApiController]
    public class CartController : ControllerBase
    {
        private readonly CartServices cartServices;


        public CartController(CartServices cartServices)
        {
            this.cartServices = cartServices;
        }

        [HttpGet("{id}")]
        public ActionResult<Cart> Get(int id)
        {
            var result = cartServices.Get(id);
            return Ok(result);
        }

        [HttpGet]
        public ActionResult<List<Cart>> GetList()
        {
            var result = cartServices.GetList();
            return Ok(result);
        }

        [HttpPost]
        public ActionResult<Cart> Create([FromBody] Cart cart)
        {
            var result = cartServices.Create(cart);
            return Ok(result);
        }

        [HttpPut("{id}")]
        public ActionResult<Cart> Update(int id, [FromBody] Cart cart)
        {
            cart.id = id;
            var result = cartServices.Update(cart);
            return Ok(result);
        }

        [HttpDelete("{id}")]
        public ActionResult<Cart> Delete(int id)
        {
            cartServices.Delete(id);
            return NoContent();
        }
    }
}
