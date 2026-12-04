using Core;
using MarketplaceAPI.Controllers.Base;
using Microsoft.AspNetCore.Cors;
using Microsoft.AspNetCore.Mvc;
using System.Linq;
using System.Web.Http;
using System.Web.Http.Cors;

namespace MarketplaceAPI.Controllers.Admin
{
    [RoutePrefix("api/admin/reviews")]
    [EnableCors(origins: "*", headers: "*", methods: "*")]
    public class ReviewsAdminController : ApiControllerBase
    {
        [HttpGet, Route("")]
        public IHttpActionResult GetAll()
        {
            RequireAdmin();
            return Ok(Core.Core.Context.Reviews.Select(r => new
            {
                r.Id,
                UserName = r.Users.Login,
                ProductName = r.Products.Name,
                r.Score,
                r.CommentText,
                Date = r.ReviewDate.ToString("dd.MM.yyyy")
            }));
        }

        [HttpDelete, Route("{id:int}")]
        public IHttpActionResult Delete(int id) { RequireAdmin(); Core.Core.DeleteReview(id); return Ok(); }
    }
}