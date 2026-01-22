using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using MinimalAPI.Endpoints;

namespace MinimalAPI.Data
{
	public static class DataExtensions
	{
		 public static void MigrateDatabase(this IApplicationBuilder app)
		 {
			using var scope = app.ApplicationServices.CreateScope();
			var db = scope.ServiceProvider.GetRequiredService<ComputerStoreContext>();
			db.Database.Migrate();
		 }

		public static void AddDatabase(this WebApplicationBuilder builder)
		{
			var connectionString = builder.Configuration.GetConnectionString("ComputerDB");
			builder.Services.AddSqlite<ComputerStoreContext>(
				connectionString
			);
		}
	}
}
