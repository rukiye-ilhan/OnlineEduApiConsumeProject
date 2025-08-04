/*using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Configuration.Json; // Bu da AddJsonFile için faydalı olabilir
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using System.IO;

namespace OnlineEdu.DataAccess.Context
{
	public class OnlineEduContextFactory : IDesignTimeDbContextFactory<OnlineEduContext>
	{
		public OnlineEduContext CreateDbContext(string[] args)
		{
			IConfigurationRoot configuration = new ConfigurationBuilder()
				.SetBasePath(Path.Combine(Directory.GetCurrentDirectory(), "../OnlineEduAPI"))
				.AddJsonFile("appsettings.json")
				.Build();

			var connectionString = configuration.GetConnectionString("SqlConnection");

			var builder = new DbContextOptionsBuilder<OnlineEduContext>();
			builder.UseSqlServer(connectionString);

			return new OnlineEduContext(builder.Options);
		}
	}
}
*/