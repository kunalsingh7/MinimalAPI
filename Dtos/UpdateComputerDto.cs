namespace MinimalAPI.Dtos
{
	public record UpdateComputerDto
	(
		string Brand,
		string CPU,
		string GPU,
		int RAM,
		decimal Price,
		int GenareId
	);	
}
