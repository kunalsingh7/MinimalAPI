using System.ComponentModel.DataAnnotations;

namespace MinimalAPI.Dtos
{
	public record ComputerDto
	(
		int Id,
		[Required]string Brand,
		string CPU,
		int RAM,
		string GPU,
		decimal Price,
		int GenareId
	);
}
