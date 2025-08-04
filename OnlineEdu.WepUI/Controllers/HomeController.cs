using Microsoft.AspNetCore.Mvc;
using OnlineEdu.WepUI.Models;
using System.Diagnostics;

namespace OnlineEdu.WepUI.Controllers
{ 
	public class HomeController : Controller
	{
		/*
		 loger interface ile bir işelm yapılmış tam oalrak nedir bütün detaylarıyla anla
		private readonly ILogger<HomeController> _logger;

		public HomeController(ILogger<HomeController> logger)
		{
			_logger = logger;
		}
		*/
		public IActionResult Index()
		{
			return View();
		}

		/*
		 Bu metotlarla işimiz yok
			public IActionResult Privacy()
		{
			return View();
		}

		[ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
		public IActionResult Error()
		{
			return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
		}*/
	}
}
