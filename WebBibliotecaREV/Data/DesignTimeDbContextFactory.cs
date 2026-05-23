using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;
using System.IO;

namespace WebBibliotecaREV.Data
{
    public class DesignTimeDbContextFactory : IDesignTimeDbContextFactory<AppDbContextREV>
    {
        public AppDbContextREV CreateDbContext(string[] args)
        {
            // Ruta base: carpeta del proyecto
            var basePath = Directory.GetCurrentDirectory();

            IConfigurationRoot configuration = new ConfigurationBuilder()
                .SetBasePath(basePath)
                .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
                .Build();

            var optionsBuilder = new DbContextOptionsBuilder<AppDbContextREV>();
            optionsBuilder.UseSqlServer(configuration.GetConnectionString("DefaultConnection"));

            return new AppDbContextREV(optionsBuilder.Options);
        }
    }
}
