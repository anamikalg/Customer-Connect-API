using System.Web.Http;
using System.Web.Http.ExceptionHandling;
using System.Web.Http.Cors;
using FluentValidation.WebApi;
using LG_CustomerDataProvider.Interface;
using LG_CustomerDataProvider.Implimentation;
using LG_CustomerDataService.Interface;
using LG_CustomerDataService.Implimentation;
using LG_CustomerService.Interface;
using LG_CustomerService.Implimentation;
using LG_Customer.ArchitectHelperModel;
using LG_Customer.Resolver;
using LG_CustomerUtility.Utility;
using Unity.Lifetime;
using Unity;
using Microsoft.Owin.Security.OAuth;

namespace LG_Customer
{
    /// <summary>
    /// WebApiConfiguration
    /// </summary>
    public static class WebApiConfig
    {
        /// <summary>
        /// Service Registration 
        /// </summary>
        /// <param name="config"></param>
        /// 
        public static void Register(HttpConfiguration config)
        {

           
            // Web API configuration and services  
            // Configure Web API to use only bearer token authentication.  
            config.SuppressDefaultHostAuthentication();
            config.Filters.Add(new HostAuthenticationFilter(OAuthDefaults.AuthenticationType));

            // Web API routes
            var cors = new EnableCorsAttribute("*", "*", "*");
            config.EnableCors(cors);

            config.Filters.Add(new ValidateModelStateFilter());
            config.MessageHandlers.Add(new ResponseWrappingHandler());
            config.Services.Replace(typeof(IExceptionLogger), new GlobalExceptionLogger());

            var container = new UnityContainer();
            // Web API configuration and services
           //config.MessageHandlers.Add(new TokenAuthentication("LG@myTrigger123", "pRoDmov@874")); //TEdAbXlUcmlnZ2VyMTIz:cFJvRG1vdkA4NzQ=
           //config.MessageHandlers.Add(new TokenAuthentication("LGTrigger", "LGTrigger")); //TEdTU0UtSW5kaWE=:VmFsdWVGaXJzdC1BUEk=

            config.DependencyResolver = new UnityResolver(container);

            //Registerd All Layer Services herewith

            //PROVIDER LAYER REGISTRATION
            
            container.RegisterType<IUserManagementProvider, UserManagementProvider>(new HierarchicalLifetimeManager());
            container.RegisterType<IServiceManagmentProvider, ServiceManagmentProvider>(new HierarchicalLifetimeManager());
            container.RegisterType<IAPPMasterProvider, APPMasterProvider>(new HierarchicalLifetimeManager());
            container.RegisterType<IMasterMaintenanceProvider, MasterMaintenanceProvider>(new HierarchicalLifetimeManager());
            container.RegisterType<IUserMaintenanceProvider, UserMaintenanceProvider>(new HierarchicalLifetimeManager());
            container.RegisterType<INotificationManagementProvider, NotificationManagementProvider>(new HierarchicalLifetimeManager());
            container.RegisterType<IReportManagementProvider, ReportManagementProvider>(new HierarchicalLifetimeManager());
            container.RegisterType<ILoyaltyPointProvider, LoyaltyPointProvider>(new HierarchicalLifetimeManager());


            //DATASERVICE LAYER REGISTRATION
            container.RegisterType<IUserManagementDataService, UserManagementDataService>(new HierarchicalLifetimeManager());
            container.RegisterType<IServiceManagmentDataService, ServiceManagmentDataService>(new HierarchicalLifetimeManager());
            container.RegisterType<IAPPMasterDataService, APPMasterDataService>(new HierarchicalLifetimeManager());
            container.RegisterType<IMasterMaintenanceDataService, MasterMaintenanceDataService>(new HierarchicalLifetimeManager());
            container.RegisterType<IUserMaintenanceDataService, UserMaintenanceDataService>(new HierarchicalLifetimeManager());
            container.RegisterType<INotificationManagementDataService, NotificationManagementDataService>(new HierarchicalLifetimeManager());
            container.RegisterType<IReportManagementDataService, ReportManagementDataService>(new HierarchicalLifetimeManager());
            container.RegisterType<ILoyaltyPointDataService, LoyaltyPointDataService>(new HierarchicalLifetimeManager());


            //SERVICE LAYER REGISTRATION
            container.RegisterType<IUserManagementService, UserManagementService>(new HierarchicalLifetimeManager());
            container.RegisterType<IServiceManagmentService, ServiceManagmentService>(new HierarchicalLifetimeManager());
            container.RegisterType<IAPPMasterService, APPMasterService>(new HierarchicalLifetimeManager());
            container.RegisterType<IMasterMaintenanceService, MasterMaintenanceService>(new HierarchicalLifetimeManager());
            container.RegisterType<IUserMaintenanceService, UserMaintenanceService>(new HierarchicalLifetimeManager());
            container.RegisterType<INotificationManagementService, NotificationManagementService>(new HierarchicalLifetimeManager());
            container.RegisterType<IReportManagementService, ReportManagementService>(new HierarchicalLifetimeManager());
            container.RegisterType<ILoyaltyPointService, LoyaltyPointService>(new HierarchicalLifetimeManager());

            config.MapHttpAttributeRoutes();

            config.Routes.MapHttpRoute(
                name: "DefaultApi",
                routeTemplate: "api/{controller}/{action}/{id}",
                defaults: new { id = RouteParameter.Optional }
            );
            //    config.Routes.MapHttpRoute(
            //    name: "version1",
            //    routeTemplate: "api/{v1}/{controller}/{action}/{id}",
            //    defaults: new { id = RouteParameter.Optional }
            //);
            //  config.Services.Replace(typeof(IHttpControllerSelector), new CustomControllerSelector(config));

            // WebAPI when dealing with JSON & JavaScript!
            // Setup json serialization to serialize classes to camel (std. Json format)
            var formatter = GlobalConfiguration.Configuration.Formatters.JsonFormatter;
            formatter.SerializerSettings.ContractResolver = new Newtonsoft.Json.Serialization.CamelCasePropertyNamesContractResolver();

            // Adding JSON type web api formatting.
            config.Formatters.Clear();
            config.Formatters.Add(formatter);

            FluentValidationModelValidatorProvider.Configure(config);
        }
    }
}
