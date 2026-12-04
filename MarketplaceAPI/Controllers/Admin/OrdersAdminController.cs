using Core;
using MarketplaceAPI.Controllers.Base;
using Microsoft.AspNetCore.Cors;
using Microsoft.AspNetCore.Mvc;
using System.Linq;
using System.Web.Http;
using System.Web.Http.Cors;

namespace MarketplaceAPI.Controllers.Admin
{
    [RoutePrefix("api/admin/orders")]
    [EnableCors(origins: "*", headers: "*", methods: "*")]
    public class OrdersAdminController : ApiControllerBase
    {
        [HttpGet, Route("")]
        public IHttpActionResult GetAll()
        {
            RequireAdmin();
            return Ok(Core.Core.GetAllOrders().Select(o => new
            {
                o.Id,
                Date = o.OrderDate.ToString("dd.MM.yyyy HH:mm"),
                UserLogin = o.Users.Login,
                o.TotalSum,
                o.DeliveryType,
                o.Status
            }));
        }

        [HttpPut, Route("{id:int}/status")]
        public IHttpActionResult ChangeStatus(int id, [FromBody] string newStatus)
        {
            RequireAdmin();
            Core.Core.UpdateOrderStatus(id, newStatus);
            return Ok();
        }
    }
}