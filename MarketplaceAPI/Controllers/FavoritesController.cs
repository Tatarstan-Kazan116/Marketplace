using Core;
using MarketplaceAPI.Controllers.Base;
using Microsoft.AspNetCore.Cors;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Linq;
using System.Web.Http;
using System.Web.Http.Cors;

namespace MarketplaceAPI.Controllers
{
    [RoutePrefix("api/favorites")]
    [EnableCors(origins: "*", headers: "*", methods: "*")]
    public class FavoritesController : ApiControllerBase
    {
        [HttpGet, Route("")]
        public IHttpActionResult GetAll()
        {
            RequireUser();
            return Ok(Core.Core.GetUserFavorites().Select(f => new
            {
                f.Id,
                f.ProductId,
                ProductName = f.Products.Name,
                Price = f.Products.Price,
                ImagePath = f.Products.ImagePath,
                CategoryName = f.Products.Categories.Name
            }));
        }

        [HttpPost, Route("toggle/{productId:int}")]
        public IHttpActionResult Toggle(int productId)
        {
            try { RequireUser(); Core.Core.ToggleFavorite(productId); return Ok(); }
            catch (Exception ex) { return BadRequest(ex.Message); }
        }

        [HttpPost, Route("move-to-cart/{productId:int}")]
        public IHttpActionResult MoveToCart(int productId)
        {
            try { RequireUser(); Core.Core.MoveFavoriteToCart(productId); return Ok(); }
            catch (Exception ex) { return BadRequest(ex.Message); }
        }
    }
}