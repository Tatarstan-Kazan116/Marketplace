using Core;
using MarketplaceAPI.Models.DTO;
using Microsoft.AspNetCore.Cors;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Linq;
using System.Web.Http;
using System.Web.Http.Cors;

namespace MarketplaceAPI.Controllers
{
    [RoutePrefix("api/products")]
    [EnableCors(origins: "*", headers: "*", methods: "*")]
    public class ProductsController : ApiController
    {
        [HttpGet, Route("")]
        public IHttpActionResult GetAll([FromUri] string search = null, [FromUri] int? categoryId = null,
                                        [FromUri] decimal? minPrice = null, [FromUri] decimal? maxPrice = null)
        {
            var products = Core.Core.GetProducts(search, categoryId, minPrice, maxPrice);
            var result = products.Select(p => new ProductDto
            {
                Id = p.Id,
                Name = p.Name,
                Price = p.Price,
                Description = p.Description,
                CategoryId = p.CategoryId,
                CategoryName = p.Categories.Name,
                ImagePath = p.ImagePath,
                StockQuantity = p.StockQuantity,
                PackQuantity = p.PackQuantity ?? 1,
                IsAvailable = p.IsAvailable,
                Rating = Core.Core.GetProductRating(p.Id)
            });
            return Ok(result);
        }

        [HttpGet, Route("{id:int}")]
        public IHttpActionResult Get(int id)
        {
            var p = Core.Core.Context.Products.Find(id);
            if (p == null) return NotFound();
            return Ok(new ProductDto
            {
                Id = p.Id,
                Name = p.Name,
                Price = p.Price,
                Description = p.Description,
                CategoryId = p.CategoryId,
                CategoryName = p.Categories.Name,
                ImagePath = p.ImagePath,
                StockQuantity = p.StockQuantity,
                PackQuantity = p.PackQuantity ?? 1,
                IsAvailable = p.IsAvailable,
                Rating = Core.Core.GetProductRating(p.Id)
            });
        }

        [HttpGet, Route("{id:int}/reviews")]
        public IHttpActionResult GetReviews(int id)
        {
            var reviews = Core.Core.GetProductReviews(id).Select(r => new ReviewDto
            {
                Id = r.Id,
                UserName = r.Users.Login,
                Score = r.Score,
                Comment = r.CommentText,
                Date = r.ReviewDate.ToString("dd.MM.yyyy HH:mm")
            });
            return Ok(reviews);
        }
    }
}