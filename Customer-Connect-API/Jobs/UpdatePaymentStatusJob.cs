using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using LG_CustomerDataProvider.Implimentation;
using LG_CustomerDataProvider.Interface;
using LG_CustomerDataService.Implimentation;
using LG_CustomerDataService.Interface;
using LG_CustomerService.Implimentation;
using LG_CustomerService.Interface;
using Quartz;

namespace LG_Customer.Jobs
{
    public class UpdatePaymentStatusJob : IJob
    {
        public void Execute(IJobExecutionContext context)
        {
            // Build provider (replace with your real implementation)
            IServiceManagmentProvider provider = new ServiceManagmentProvider();

            // Build data service
            IServiceManagmentDataService dataService = new ServiceManagmentDataService(provider);

            // Build service
            IServiceManagmentService service = new ServiceManagmentService(dataService);

            // Call method
            var status = service.UpdatePaymentStatus();
        }
    }
}