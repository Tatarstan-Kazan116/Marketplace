using Core;
using MarketplaceAPI.Controllers.Base;
using MarketplaceAPI.Models.DTO;
using Microsoft.AspNetCore.Cors;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Linq;
using System.Web.Http;
using System.Web.Http.Cors;

namespace MarketplaceAPI.Controllers
{
    [RoutePrefix("api/orders")]
    [EnableCors(origins: "*", headers: "*", methods: "*")]
    public class OrdersController : ApiControllerBase
    {
        [HttpPost, Route("checkout")]
        public IHttpActionResult Checkout([FromBody] CheckoutDto dto)
        {
            try
            {
                RequireUser();
                var order = Core.Core.Checkout(dto.DeliveryType, dto.PickupPointId, dto.Address);
                return Ok(MapOrder(order));
            }
            catch (Exception ex) { return BadRequest(ex.Message); }
        }

        [HttpPost, Route("buy-now")]
        public IHttpActionResult BuyNow([FromBody] BuyNowDto dto)
        {
            try
            {
                RequireUser();
                var order = Core.Core.BuyNow(dto.ProductId, dto.Quantity, dto.DeliveryType, dto.PickupPointId, dto.Address);
                return Ok(MapOrder(order));
            }
            catch (Exception ex) { return BadRequest(ex.Message); }
        }

        [HttpGet, Route("history")]
        public IHttpActionResult History([FromUri] bool newFirst = true)
        {
            RequireUser();
            return Ok(Core.Core.GetUserOrders(newFirst).Select(MapOrder));
        }

        [HttpGet, Route("{id:int}")]
        public IHttpActionResult Get(int id)
        {
            var user = RequireUser();
            var order = Core.Core.Context.Orders.Find(id);
            if (order == null) return NotFound();
            if (order.UserId != user.Id && !Core.Core.IsAdmin()) return BadRequest("Нет доступа");

            return Ok(new
            {
                Order = MapOrder(order),
                Items = order.OrderItems.Select(i => new
                {
                    i.ProductId,
                    ProductName = i.Products.Name,
                    i.Quantity,
                    Price = i.PriceAtPurchase,
                    Sum = i.PriceAtPurchase * i.Quantity
                })
            });
        }

        private OrderResponseDto MapOrder(Orders o) => new OrderResponseDto
        {
            Id = o.Id,
            OrderDate = o.OrderDate.ToString("dd.MM.yyyy HH:mm"),
            TotalSum = o.TotalSum,
            Status = o.Status,
            DeliveryType = o.DeliveryType,
            DeliveryInfo = o.DeliveryType == "Pickup"
                ? $"{o.PickupPoints?.Name} — {o.PickupPoints?.Address}"
                : o.DeliveryAddress
        };
    }
}