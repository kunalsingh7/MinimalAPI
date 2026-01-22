namespace MinimalAPI.Models
{
	public class ComputerModel
	{
		public int Id { get; set; }
		public string? Brand { get; set; }
		public string? CPU { get; set; }
		public int RAM { get; set; }
		public string? GPU { get; set; }
		public decimal Price { get; set; }
		public int GenareId { get; set; }
	}
}
