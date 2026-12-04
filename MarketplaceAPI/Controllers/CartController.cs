using Core;
using MarketplaceAPI.Controllers.Base;
using MarketplaceAPI.Models.DTO;
using Microsoft.AspNetCore.Cors;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Linq;
using System.Net.Http;
using System.Web.Http;
using System.Web.Http.Cors;

namespace MarketplaceAPI.Controllers
{
    [RoutePrefix("api/cart")]
    [EnableCors(origins: "*", headers: "*", methods: "*")]
    public class CartController : ApiControllerBase
    {
        [HttpGet, Route("")]
        public IHttpActionResult GetCart()
        {
            RequireUser();
            var cart = Core.Core.GetUserCart();
            var items = cart.CartItems.Select(ci => new CartItemDto
            {
                Id = ci.Id,
                ProductId = ci.ProductId,
                ProductName = ci.Products.Name,
                ImagePath = ci.Products.ImagePath,
                Price = ci.Products.Price,
                Quantity = ci.Quantity,
                Sum = ci.Products.Price * ci.Quantity
            });
            return Ok(new { Items = items, Total = Core.Core.GetCartTotal() });
        }

        [HttpPost, Route("add")]
        public IHttpActionResult Add([FromBody] AddToCartDto dto)
        {
            try { RequireUser(); Core.Core.AddToCart(dto.ProductId, dto.Quantity); return Ok(); }
            catch (Exception ex) { return BadRequest(ex.Message); }
        }

        [HttpPut, Route("{id:int}")]
        public IHttpActionResult Update(int id, [FromBody] UpdateCartItemDto dto)
        {
            try { RequireUser(); Core.Core.UpdateCartItem(id, dto.Quantity); return Ok(); }
            catch (Exception ex) { return BadRequest(ex.Message); }
        }

        [HttpDelete, Route("{id:int}")]
        public IHttpActionResult Remove(int id)
        {
            RequireUser();
            Core.Core.RemoveCartItem(id);
            return Ok();
        }
    }
}