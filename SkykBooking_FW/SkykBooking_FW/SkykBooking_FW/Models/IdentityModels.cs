using System.Data.Entity;
using System.Security.Claims;
using System.Threading.Tasks;
using Microsoft.AspNet.Identity;
using Microsoft.AspNet.Identity.EntityFramework;
using System.Collections.Generic;

namespace SkykBooking_FW.Models
{
    // You can add profile data for the user by adding more properties to your ApplicationUser class, please visit https://go.microsoft.com/fwlink/?LinkID=317594 to learn more.
    public class ApplicationUser : IdentityUser
    {
        public string HoTen { get; set; }
        public virtual ICollection<DatVe> DatVes { get; set; }
        public async Task<ClaimsIdentity> GenerateUserIdentityAsync(UserManager<ApplicationUser> manager)
        {
            // Note the authenticationType must match the one defined in CookieAuthenticationOptions.AuthenticationType
            var userIdentity = await manager.CreateIdentityAsync(this, DefaultAuthenticationTypes.ApplicationCookie);
            // Add custom user claims here
            return userIdentity;
        }
    }

    public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
    {
        public ApplicationDbContext()
            : base("DefaultConnection", throwIfV1Schema: false)
        {
        }
        public DbSet<SanBay> SanBays { get; set; }
        public DbSet<DoiTac> DoiTacs { get; set; }
        public DbSet<ChuyenBay> ChuyenBays { get; set; }
        public DbSet<DatVe> DatVes { get; set; }
        public DbSet<HanhKhach> HanhKhachs { get; set; }
        public static ApplicationDbContext Create()
        {
            return new ApplicationDbContext();
        }
        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<ChuyenBay>()
                .HasRequired(c => c.SanBayDi)
                .WithMany(s => s.ChuyenBayDis)
                .HasForeignKey(c => c.MaSanBayDi)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<ChuyenBay>()
                .HasRequired(c => c.SanBayDen)
                .WithMany(s => s.ChuyenBayDens)
                .HasForeignKey(c => c.MaSanBayDen)
                .WillCascadeOnDelete(false);
        }
    }
}