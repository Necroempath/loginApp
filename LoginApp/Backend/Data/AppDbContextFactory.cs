using LoginApp.Backend.Configurtors;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;

namespace LoginApp.Backend.Data;

public class AppDbContextFactory : IDesignTimeDbContextFactory<AppDbContext>
{
    public AppDbContext CreateDbContext(string[] args)
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseSqlServer(JsonConfigurationBuilder.GetBuilder().GetConnectionString("Default"))
            .Options;
        
        return new AppDbContext(options);
    }
}