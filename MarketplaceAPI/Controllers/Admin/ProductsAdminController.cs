using Core;
using MarketplaceAPI.Controllers.Base;
using MarketplaceAPI.Models.DTO;
using Microsoft.AspNetCore.Cors;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Web.Http;
using System.Web.Http.Cors;

namespace MarketplaceAPI.Controllers.Admin
{
    [RoutePrefix("api/admin/products")]
    [EnableCors(origins: "*", headers: "*", methods: "*")]
    public class ProductsAdminController : ApiControllerBase
    {
        [HttpPost, Route("")]
        public IHttpActionResult Create([FromBody] ProductCreateDto dto)
        {
            try
            {
                RequireAdmin();
                Core.Core.AddProduct(dto.Name, dto.Price, dto.Description, dto.CategoryId,
                    dto.ImagePath, dto.StockQuantity, dto.PackQuantity, dto.IsAvailable);
                return Ok();
            }
            catch (Exception ex) { return BadRequest(ex.Message); }
        }

        [HttpPut, Route("{id:int}")]
        public IHttpActionResult Update(int id, [FromBody] ProductCreateDto dto)
        {
            try
            {
                RequireAdmin();
                Core.Core.UpdateProduct(id, dto.Name, dto.Price, dto.Description, dto.CategoryId,
                    dto.ImagePath, dto.StockQuantity, dto.PackQuantity, dto.IsAvailable);
                return Ok();
            }
            catch (Exception ex) { return BadRequest(ex.Message); }
        }

        [HttpDelete, Route("{id:int}")]
        public IHttpActionResult Delete(int id)
        {
            RequireAdmin();
            Core.Core.DeleteProduct(id);
            return Ok();
        }
    }
}