using Microsoft.AspNet.Identity.EntityFramework;
using Microsoft.AspNet.Identity;
using Microsoft.Owin;
using Owin;
using SkykBooking_FW.Models;

[assembly: OwinStartupAttribute(typeof(SkykBooking_FW.Startup))]
namespace SkykBooking_FW
{
    public partial class Startup
    {
        public void Configuration(IAppBuilder app)
        {
            ConfigureAuth(app);
        }
        private void CreateRolesAndUsers()
        {
            ApplicationDbContext context = new ApplicationDbContext();

            var roleManager = new RoleManager<IdentityRole>(new RoleStore<IdentityRole>(context));
            var userManager = new ApplicationUserManager(new UserStore<ApplicationUser>(context));

            if (!roleManager.RoleExists("Admin"))
            {
                var role = new IdentityRole();
                role.Name = "Admin";
                roleManager.Create(role);

                var user = new ApplicationUser
                {
                    UserName = "admin@skyk.vn", 
                    Email = "admin@skyk.vn"
                };

                string userPassword = "AdminUser@2025!";

                var result = userManager.Create(user, userPassword);

                if (result.Succeeded)
                {
                    userManager.AddToRole(user.Id, "Admin");

                    System.Diagnostics.Debug.WriteLine("Tạo người dùng Admin thành công.");
                }
                else
                {
                    System.Diagnostics.Debug.WriteLine("LỖI TẠO USER ADMIN:");
                    foreach (var error in result.Errors)
                    {
                        System.Diagnostics.Debug.WriteLine($"- {error}");
                    }
                }
            }
        }
    }
}
