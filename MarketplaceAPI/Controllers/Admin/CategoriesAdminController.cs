using Core;
using MarketplaceAPI.Controllers.Base;
using Microsoft.AspNetCore.Cors;
using Microsoft.AspNetCore.Mvc;
using System.Web.Http;
using System.Web.Http.Cors;


namespace MarketplaceAPI.Controllers.Admin
{
    [RoutePrefix("api/admin/categories")]
    [EnableCors(origins: "*", headers: "*", methods: "*")]
    public class CategoriesAdminController : ApiControllerBase
    {
        [HttpPost, Route("")]
        public IHttpActionResult Create([FromBody] string name) { RequireAdmin(); Core.Core.AddCategory(name); return Ok(); }

        [HttpPut, Route("{id:int}")]
        public IHttpActionResult Update(int id, [FromBody] string name) { RequireAdmin(); Core.Core.UpdateCategory(id, name); return Ok(); }

        [HttpDelete, Route("{id:int}")]
        public IHttpActionResult Delete(int id) { RequireAdmin(); Core.Core.DeleteCategory(id); return Ok(); }
    }
}