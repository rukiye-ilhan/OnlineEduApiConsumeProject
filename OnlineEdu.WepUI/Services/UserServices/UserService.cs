using Microsoft.AspNetCore.Identity;
using OnlineEdu.Entity.Entities;
using OnlineEdu.WepUI.DTOs.UserDtos;

namespace OnlineEdu.WepUI.Services.UserServices
{
	public class UserService(UserManager<AppUser> _userManager, SignInManager<AppUser> _signInManager,RoleManager<AppRole> roleManager) : IUserService
	{
		//private object _signInManager;

		public Task<bool> AssignRoleAsync(AssignRoleDto assignRoleDto)
		{
			throw new NotImplementedException();
		}

		public Task<bool> CreateRoleAsync(UserRoleDto userRoleDto)
		{
			throw new NotImplementedException();
		}

		public async Task<IdentityResult> CreateUserAsync(UserRegisterDto userRegisterDto)
		{
			var user = new AppUser
			{
				FirstName = userRegisterDto.FirstName,
				lastName = userRegisterDto.LastName,
				UserName = userRegisterDto.UserName,
				Email = userRegisterDto.Email,
			};
			if (userRegisterDto.Password != userRegisterDto.ConfirmPassword)
			{
				return new IdentityResult();
			}
			return await _userManager.CreateAsync(user, userRegisterDto.Password);
		}
	

		public async Task<string> LoginAsync(UserLoginDto userLoginDto)
		{
			var user = await _userManager.FindByEmailAsync(userLoginDto.Email);
			if (user == null)
			{
				return null;
			}
			var result = await _signInManager.PasswordSignInAsync(user, userLoginDto.Password, false, false);
			if (!result.Succeeded)
			{
				return null;
			}
			else
			{
				var IsAdmin = await _userManager.IsInRoleAsync(user, "Admin");
				if (IsAdmin) { return "Admin"; }
				var IsTeacher = await _userManager.IsInRoleAsync(user, "Teacher");
				if (IsTeacher) { return "Teacher"; }
				var IsStudent = await _userManager.IsInRoleAsync(user, "Student");
				if (!IsStudent) { return "Student"; }
			}
			return null;
		}

		public Task<bool> LoginAsyncc(UserLoginDto userLoginDto)
		{
			throw new NotImplementedException();
		}

		public Task<bool> LogoutAsync()
		{
			throw new NotImplementedException();
		}
	}
}
