using Core;
using MarketplaceAPI.Controllers.Base;
using Microsoft.AspNetCore.Cors;
using Microsoft.AspNetCore.Mvc;
using System.Web.Http;
using System.Web.Http.Cors;

namespace MarketplaceAPI.Controllers.Admin
{
    [RoutePrefix("api/admin/pickup-points")]
    [EnableCors(origins: "*", headers: "*", methods: "*")]
    public class PickupPointsAdminController : ApiControllerBase
    {
        public class PvzDto { public string Name { get; set; } public string Address { get; set; } }

        [HttpPost, Route("")]
        public IHttpActionResult Create([FromBody] PvzDto dto) { RequireAdmin(); Core.Core.AddPickupPoint(dto.Name, dto.Address); return Ok(); }

        [HttpPut, Route("{id:int}")]
        public IHttpActionResult Update(int id, [FromBody] PvzDto dto) { RequireAdmin(); Core.Core.UpdatePickupPoint(id, dto.Name, dto.Address); return Ok(); }

        [HttpDelete, Route("{id:int}")]
        public IHttpActionResult Delete(int id) { RequireAdmin(); Core.Core.DeletePickupPoint(id); return Ok(); }
    }
}