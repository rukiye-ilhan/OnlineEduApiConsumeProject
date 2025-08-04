using Microsoft.AspNetCore.Mvc;
using OnlineEdu.WepUI.DTOs.UserDtos;
using OnlineEdu.WepUI.Services.UserServices;

namespace OnlineEdu.WepUI.Controllers
{
	public class LoginController(IUserService _userService) : Controller
	{
		public IActionResult SıgnIn()
		{
			return View();
		}
		
		[HttpPost]
		public async Task<IActionResult> SignIn(UserLoginDto userLoginDto)
		{
			// Kullanıcının rolünü almak için giriş işlemi yapılır
			var userRole = await _userService.LoginAsync(userLoginDto);

			// Eğer kullanıcı Admin ise Admin alanındaki About controller'ına yönlendirilir
			if (userRole == "Admin")
			{
				return RedirectToAction("Index", "About", new { area = "Admin" });
			}

			// Eğer kullanıcı Teacher ise Teacher alanındaki MyCourse controller'ına yönlendirilir
			if (userRole == "Teacher")
			{
				return RedirectToAction("Index", "MyCourse", new { area = "Teacher" });
			}

			// Eğer kullanıcı Student ise Student alanındaki CourseRegister controller'ına yönlendirilir
			if (userRole == "Student")
			{
				return RedirectToAction("Index", "CourseRegister", new { area = "Student" });
			}

			// Yukarıdaki rollerden hiçbiri eşleşmezse, hata mesajı gösterilir
			else
			{
				ModelState.AddModelError("", "Email veya Şifre Hatalı");
				return View();
			}
		}


	}
}
