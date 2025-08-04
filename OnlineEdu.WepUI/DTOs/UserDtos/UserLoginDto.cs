using Microsoft.EntityFrameworkCore.Metadata.Conventions;

namespace OnlineEdu.WepUI.DTOs.UserDtos
{
	public class UserLoginDto
	{
		public string Email { get; set; }
		public string Password { get; set; }
	}
}
