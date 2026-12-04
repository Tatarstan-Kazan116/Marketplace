using Core;
using Microsoft.AspNetCore.Cors;
using Microsoft.AspNetCore.Mvc;
using System.Web.Http;
using System.Web.Http.Cors;

namespace MarketplaceAPI.Controllers
{
    [RoutePrefix("api/categories")]
    [EnableCors(origins: "*", headers: "*", methods: "*")]
    public class CategoriesController : ApiController
    {
        [HttpGet, Route("")]
        public IHttpActionResult GetAll() => Ok(Core.Core.GetCategories().Select(c => new { c.Id, c.Name }));
    }
}