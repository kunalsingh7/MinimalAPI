using System.ComponentModel.DataAnnotations;

namespace MinimalAPI.Dtos
{
	public record CreateComputerDto
	(
		[Required]string	Brand,
		string	CPU,
		[ Range(8,32)] int		RAM,
		string	GPU,
		decimal	Price,
		int GenareId
	);
}
