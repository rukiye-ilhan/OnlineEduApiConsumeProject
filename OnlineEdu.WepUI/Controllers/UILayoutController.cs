using Microsoft.AspNetCore.Mvc;

namespace OnlineEdu.WepUI.Controllers
{
	public class UILayoutController : Controller
	{
		public IActionResult Layout()
		{
			return View();
		}
	}
}
