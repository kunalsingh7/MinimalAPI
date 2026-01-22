namespace MinimalAPI.Models
{
	public class OrderModel
	{
		public int Id { get; set; }
		public int ComputerId { get; set; }
		public string CustomerName { get; set; }
		public string ItemId { get; set; }
		public string ItemName { get; set; }
		public DateTime OrderDate { get; set; }
		
	}
}
