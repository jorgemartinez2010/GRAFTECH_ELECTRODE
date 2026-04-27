using Serilog;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Web.Optimization;
using System.Web.Routing;
using System.IO;

namespace GRAFTECH
{
    public class MvcApplication : System.Web.HttpApplication
    {
        protected void Application_Start()
        {
            AreaRegistration.RegisterAllAreas();
            FilterConfig.RegisterGlobalFilters(GlobalFilters.Filters);
            RouteConfig.RegisterRoutes(RouteTable.Routes);
            BundleConfig.RegisterBundles(BundleTable.Bundles);

            try
            {
                // Carpeta segura dentro de App_Data
                var logDir = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "App_Data", "Logs");

                if (!Directory.Exists(logDir))
                {
                    Directory.CreateDirectory(logDir);
                }

                var filePath = Path.Combine(logDir, "log.txt");

                Log.Logger = new LoggerConfiguration()
                    .MinimumLevel.Debug()
                    .WriteTo.File(
                        Path.Combine(logDir, "log-.txt"),
                        rollingInterval: RollingInterval.Day,
                        retainedFileCountLimit: 30 // conserva 30 días
                    )
                    .CreateLogger();

                Log.Information("Aplicación iniciada correctamente - ");
            }
            catch (Exception ex)
            {
                System.Diagnostics.Trace.WriteLine("Error inicializando logger: " + ex.Message);
            }
        }
        protected void Application_Error()
        {
            Exception ex = Server.GetLastError();
            Log.Fatal(ex, "Error global");
            Server.ClearError();
            Response.Redirect("~/Home/ErrorHandler");
        }
    }
}
