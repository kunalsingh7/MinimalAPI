using Microsoft.EntityFrameworkCore;
using MinimalAPI.Models;

namespace MinimalAPI.Data
{
	public class ComputerStoreContext(DbContextOptions<ComputerStoreContext> options) : DbContext(options)
	{
		public DbSet<ComputerModel> Computers => Set<ComputerModel>();
		public DbSet<GenareModel> Genares => Set<GenareModel>();
		public DbSet<OrderModel> Orders => Set<OrderModel>();
	}
}
