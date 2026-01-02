using Microsoft.Owin;
using Owin;

[assembly: OwinStartupAttribute(typeof(WebDoGiaDung.Startup))]
namespace WebDoGiaDung
{
    public partial class Startup
    {
        public void Configuration(IAppBuilder app)
        {
            ConfigureAuth(app);
        }
    }
}
