using LG_Customer.Jobs;
using LG_CustomerUtility.Utility;
using Quartz;
using Quartz.Impl;
using System;
using System.Security.Claims;
using System.Web;
using System.Web.Helpers;
using System.Web.Http;
using System.Web.Mvc;
using System.Web.Optimization;
using System.Web.Routing;

namespace LG_Customer
{
    public class WebApiApplication : System.Web.HttpApplication
    {
        protected void Application_Start()
        {
            AreaRegistration.RegisterAllAreas();
            GlobalConfiguration.Configure(WebApiConfig.Register);
            FilterConfig.RegisterGlobalFilters(GlobalFilters.Filters);
            RouteConfig.RegisterRoutes(RouteTable.Routes);
            BundleConfig.RegisterBundles(BundleTable.Bundles);

            AntiForgeryConfig.UniqueClaimTypeIdentifier = ClaimTypes.Name;
            CustomLogging.Initialize(Server.MapPath("~"));

            IScheduler scheduler = StdSchedulerFactory.GetDefaultScheduler();
            scheduler.Start();

           /* IJobDetail job = JobBuilder.Create<UpdatePaymentStatusJob>()
                                       .WithIdentity("paymentJob", "group1")
                                       .Build();

            ITrigger trigger = TriggerBuilder.Create()
                .WithIdentity("paymentTrigger", "group1")
                .StartNow()
                .WithSimpleSchedule(x => x.WithIntervalInMinutes(60).RepeatForever())
                .Build();

            scheduler.ScheduleJob(job, trigger);*/
        }

        protected void Application_PreSendRequestHeaders()
        {
            Response.Headers.Remove("Server");
            Response.Headers.Remove("X-AspNet-Version");
            Response.Headers.Remove("X-AspNetMvc-Version");
        }


    }
}
