using Microsoft.Owin;
using Owin;
using System.Web;
using System.Web.Http.WebHost;
using System.Web.Routing;
using System.Web.SessionState;

[assembly: OwinStartupAttribute(typeof(LG_Customer.Startup))]
namespace LG_Customer
{
    public partial class Startup
    {
        
        public void Configuration(IAppBuilder app)
        {
            ConfigureAuth(app);
            
        }
       
    }
   
}