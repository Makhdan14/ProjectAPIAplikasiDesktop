using Api1.Services;
using Microsoft.AspNetCore.Mvc;
using Api1.Models;
using Microsoft.AspNetCore.Authorization;

namespace Api1.Controllers
{
    [Authorize]
    [Route("produk")]
    [ApiController]
    public class ProdukController : ControllerBase
    {
        private readonly ProdukServices produkServices;
    

      public ProdukController(ProdukServices produkServices)
      {
         this.produkServices = produkServices;
      }

      [HttpGet("{id}")]
      public ActionResult<Produk> Get(int id)
      {
         var result = produkServices.Get(id);
         return Ok(result);
      }

      [HttpGet]
      public ActionResult<List<Produk>> GetList()
      {
          var result = produkServices.GetList();
          return Ok(result);
      }

      [HttpPost]
      public ActionResult<Produk> Create([FromBody] Produk produk)
      {
          var result = produkServices.Create(produk);
          return Ok(result);
      }

      [HttpPut("{id}")]
      public ActionResult<Produk> Update(int id, [FromBody] Produk produk)
      {
          produk.id = id;
          var result = produkServices.Update(produk);
          return Ok(result);
      }

      [HttpDelete("{id}")]
      public ActionResult<Produk> Delete(int id)
      {
          produkServices.Delete(id);
          return NoContent();
      }
    }
}
