using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore.SqlServer.Query.Internal;
using OnlineEdu.WepUI.DTOs.UserDtos;

namespace OnlineEdu.WepUI.Services.UserServices
{
	public interface IUserService
	{
		//Task<IdentityResult> bunla bunun Task<bool> arasındaki fark nedir 
		Task<IdentityResult> CreateUserAsync(UserRegisterDto userRegisterDto);
		Task<string> LoginAsync(UserLoginDto userLoginDto);
		Task<bool> LogoutAsync();
		Task<bool> CreateRoleAsync(UserRoleDto userRoleDto);
		//Kullanıcıya rol atama işlemi
		Task<bool> AssignRoleAsync(AssignRoleDto assignRoleDto);
		Task<bool> LoginAsyncc(UserLoginDto userLoginDto);
		//Bu servisleri implement edeceğimiz sınıfları oluşturacağız
	}
}
