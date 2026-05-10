using Microsoft.Owin;
using Owin;

[assembly: OwinStartupAttribute(typeof(HR.CalibreWebSol.Startup))]
namespace HR.CalibreWebSol
{
    public partial class Startup
    {
        public void Configuration(IAppBuilder app)
        {
            ConfigureAuth(app);
        }
    }
}
