using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Headers;
using System.Web.Http;

namespace Middleware
{
    public static class WebApiConfig
    {
        public static void Register(HttpConfiguration config)
        {
            // Remove o JSON como formato de resposta, forçando o uso de XML
            config.Formatters.Remove(config.Formatters.JsonFormatter);
            // Define o XML como formato padrão de resposta
            config.Formatters.XmlFormatter.UseXmlSerializer = true;

            // Configuração e serviços do Web API

            // Habilita rotas baseadas em atributos nos controllers
            config.MapHttpAttributeRoutes();

            // Define a rota padrão
            config.Routes.MapHttpRoute(
                name: "DefaultApi",
                routeTemplate: "api/{controller}/{id}",
                defaults: new { id = RouteParameter.Optional } // O parâmetro 'id' é opcional
            );
        }
    }
}