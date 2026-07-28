using Microsoft.EntityFrameworkCore;
using UgrataraConstruction.Models.ViewModel;

namespace UgrataraConstruction.Models
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<QuoteRequest> QuoteRequests { get; set; }
        public DbSet<Contact> Contacts { get; set; } 
        public DbSet<Service> Services { get; set; }

        public DbSet<Project> Projects { get; set; }

        public DbSet<Admin> Admin { get; set; }
    }
}
