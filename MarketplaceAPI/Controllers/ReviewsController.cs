using Core;
using MarketplaceAPI.Controllers.Base;
using MarketplaceAPI.Models.DTO;
using Microsoft.AspNetCore.Cors;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Web.Http;
using System.Web.Http.Cors;

namespace MarketplaceAPI.Controllers
{
    [RoutePrefix("api/reviews")]
    [EnableCors(origins: "*", headers: "*", methods: "*")]
    public class ReviewsController : ApiControllerBase
    {
        [HttpPost, Route("")]
        public IHttpActionResult Create([FromBody] CreateReviewDto dto)
        {
            try { RequireUser(); Core.Core.AddReview(dto.ProductId, dto.Score, dto.Comment); return Ok(); }
            catch (Exception ex) { return BadRequest(ex.Message); }
        }
    }
}