using MinimalAPI.Data;
using MinimalAPI.Dtos;
using MinimalAPI.Models;

namespace MinimalAPI.Endpoints
{
	public static class Computer
	{
		public static void MapComputerEndpoitns(this WebApplication web)
		{
			var group = web.MapGroup("/computers");

			group.MapGet("/", (ComputerStoreContext dbContext) =>
			{
				return dbContext.Computers.ToList();
			}).WithName("GetComputer");

			group.MapGet("/{id}", (int id, ComputerStoreContext dbContext) =>
			{
				var computer = dbContext.Computers.FirstOrDefault(C => C.Id == id);
				if (computer is null)
					Results.NotFound();
				return computer;
			});

			group.MapPost("/", (CreateComputerDto newComputer, ComputerStoreContext dbContext) =>
			{
				ComputerModel computerToAdd = new()
				{
					Brand = newComputer.Brand,
					CPU = newComputer.CPU,
					RAM = newComputer.RAM,
					GPU = newComputer.GPU,
					Price = newComputer.Price,
					GenareId = newComputer.GenareId
				};
				dbContext.Computers.Add(computerToAdd);
				dbContext.SaveChanges();
				return Results.CreatedAtRoute("GetComputer", new { id = computerToAdd.Id }, computerToAdd);
			});

			group.MapPut("/{id}", (int id, UpdateComputerDto updatedComputer, ComputerStoreContext dbContext) =>
			{
				var computer = dbContext.Computers.Find(id);
				if (computer is null)
					return Results.NotFound();

				computer.Brand = updatedComputer.Brand;
				computer.CPU = updatedComputer.CPU;
				computer.RAM = updatedComputer.RAM;
				computer.GPU = updatedComputer.GPU;
				computer.Price = updatedComputer.Price;
				computer.GenareId = updatedComputer.GenareId;
				
				dbContext.Computers.Update(computer);
				dbContext.SaveChanges();
				return Results.NoContent();
			});

			group.MapDelete("/{id}", (int id, ComputerStoreContext dbContext) =>
			{
				var computer = dbContext.Computers.Any(c => c.Id == id);
				if (computer is false)
					return Results.NotFound();
				dbContext.Computers.Remove(new ComputerModel() { Id = id });
				dbContext.SaveChanges();
				return Results.NoContent();
			});
		}
		
	}
}
