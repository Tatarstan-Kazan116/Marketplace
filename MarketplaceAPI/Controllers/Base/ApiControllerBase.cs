using System;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using Core;
using System.Web.Http.Cors;

namespace MarketplaceAPI.Controllers.Base
{
    public class ApiControllerBase : ApiController
    {
        // Простая "токен"-аутентификация: в заголовке Authorization передаём userId
        protected Users GetCurrentUser()
        {
            var authHeader = Request.Headers.Authorization;
            if (authHeader == null || authHeader.Scheme != "Bearer")
                throw new HttpResponseException(Request.CreateErrorResponse(HttpStatusCode.Unauthorized, "Требуется авторизация"));

            if (!int.TryParse(authHeader.Parameter, out int userId))
                throw new HttpResponseException(Request.CreateErrorResponse(HttpStatusCode.Unauthorized, "Неверный токен"));

            var user = Core.Core.Context.Users.FirstOrDefault(u => u.Id == userId);
            if (user == null)
                throw new HttpResponseException(Request.CreateErrorResponse(HttpStatusCode.Unauthorized, "Пользователь не найден"));

            // Для совместимости с Core (статический CurrentUser)
            Core.Core.CurrentUser = user;
            return user;
        }

        protected Users RequireUser()
        {
            var user = GetCurrentUser();
            if (user.Roles.RoleName != "User" && user.Roles.RoleName != "Admin")
                throw new HttpResponseException(Request.CreateErrorResponse(HttpStatusCode.Forbidden, "Требуется роль User"));
            return user;
        }

        protected Users RequireAdmin()
        {
            var user = GetCurrentUser();
            if (user.Roles.RoleName != "Admin")
                throw new HttpResponseException(Request.CreateErrorResponse(HttpStatusCode.Forbidden, "Требуется роль Admin"));
            return user;
        }
    }
}