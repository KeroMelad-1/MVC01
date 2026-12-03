using Microsoft.AspNetCore.Mvc;
using MVC01.Models;
namespace MVC_Project.Controllers
{
   // [Route("Test")]
    public class ProductsController : Controller
    {
        public IActionResult Search(ProductFilter filter)
        {
            return View();
        }
        public IActionResult GetGetProduct([FromQuery]int id,[FromQuery(Name ="id2")]int anotherId)
        {
           return Json(new  { id = id, anotherId = anotherId });
        }

        #region
        [HttpGet("Json")]
        public IActionResult JsonAction()
        {
            return Json("hello from json action");
        }


        [HttpGet("productByCode/{Code:int}")]
        public IActionResult GetByCode(int Code)
        {
            return Json(new Product { Id = Code, Name = "Laptop" });
        }
    }
        #endregion

}