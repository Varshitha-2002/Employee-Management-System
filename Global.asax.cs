using System;
using System.Web;
using System.Web.Http;
using System.Web.Mvc;
using System.Web.Routing;
using EmployeeForm;

namespace EmployeeForm
{
    public class MvcApplication : HttpApplication
    {
        protected void Application_Start()
        {
            // Register MVC Areas
            AreaRegistration.RegisterAllAreas();

            // Register Web API Routes
            GlobalConfiguration.Configure(WebApiConfig.Register);

            // Register MVC Routes
            RouteConfig.RegisterRoutes(RouteTable.Routes);
        }
    }
}
