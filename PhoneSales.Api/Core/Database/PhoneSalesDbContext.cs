using Microsoft.EntityFrameworkCore;
using PhoneSales.Api.Core.Entities;

namespace PhoneSales.Api.Core.Database;

public class PhoneSalesDbContext : DbContext
{
    public DbSet<PhoneModel> PhoneModels { get; set; }

    public DbSet<Attachments> Attachments { get; set; }

    public PhoneSalesDbContext(DbContextOptions<PhoneSalesDbContext> options)
        : base(options)
    {

    }
}
