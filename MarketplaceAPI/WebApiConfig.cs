using Microsoft.AspNetCore.Cors;
using System.Web.Http;
using System.Web.Http.Cors;

namespace MarketplaceAPI
{
    public static class WebApiConfig
    {
        public static void Register(HttpConfiguration config)
        {
            // Включаем CORS, чтобы WPF мог обращаться к API
            config.EnableCors(new EnableCorsAttribute("*", "*", "*"));

            // Маршруты API
            config.MapHttpAttributeRoutes();
            config.Routes.MapHttpRoute(
                name: "DefaultApi",
                routeTemplate: "api/{controller}/{action}/{id}",
                defaults: new { id = RouteParameter.Optional }
            );

            // JSON вместо XML
            var json = config.Formatters.JsonFormatter;
            json.SerializerSettings.ReferenceLoopHandling = Newtonsoft.Json.ReferenceLoopHandling.Ignore;
            config.Formatters.Remove(config.Formatters.XmlFormatter);
        }
    }
}