using Microsoft.AspNetCore.Mvc;
using OnlineEdu.WepUI.DTOs.UserDtos;
using OnlineEdu.WepUI.Services.UserServices;

namespace OnlineEdu.WepUI.Controllers
{
	public class RegisterController(IUserService _userService) : Controller
	{
		public IActionResult SignUp()
		{
			return View();
		}

		[HttpPost]
		public async Task<IActionResult> SignUp(UserRegisterDto userRegisterDto)
		{
			var result = await _userService.CreateUserAsync(userRegisterDto);
			if (!result.Succeeded || !ModelState.IsValid) 
			{ 
				foreach (var item in result.Errors)
				{
					//item.Code, 
					ModelState.AddModelError("", item.Description);
				}
				return View();
			}

			return RedirectToAction("Index", "Login");
		}
	}
}
