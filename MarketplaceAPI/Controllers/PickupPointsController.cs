using Core;
using Microsoft.AspNetCore.Cors;
using Microsoft.AspNetCore.Mvc;
using System.Web.Http;
using System.Web.Http.Cors;

namespace MarketplaceAPI.Controllers
{
    [RoutePrefix("api/pickup-points")]
    [EnableCors(origins: "*", headers: "*", methods: "*")]
    public class PickupPointsController : ApiController
    {
        [HttpGet, Route("")]
        public IHttpActionResult GetAll() => Ok(Core.Core.GetPickupPoints().Select(p => new { p.Id, p.Name, p.Address }));
    }
}