using Microsoft.AspNetCore.Mvc;
using OnlineEdu.WepUI.DTOs.AboutDtos;
using OnlineEdu.WepUI.Helpers;

namespace OnlineEdu.WepUI.Areas.Admin.Controllers
{
	//uanble to connect to wep server hatası verid bunun sebebi [Area("Admin")] şeklinde Area alanını belirtmememizdi
	[Area("Admin")]
	//[Route("[area]/[controller]/[action]/{id?}")]//Admin aresındaki about controllerdaki index actioan gitti


	public class AboutController: Controller	
	{
		private readonly HttpClient _client;

		//HttpClientInstance.CreateClient();
		//primary constructuor kullanaral HttpClient dan bir client nesnesi oluşturarak client tarafından istek yapacağım
		//Index alanında consume işlemini yapmak.Consume işlemini yapmak için program.cs tarafına ilgili servisi eklememiz gerekiyor
		public AboutController()
		{
			_client = HttpClientInstance.CreateClient();
			// ***** BURAYI AKTİF EDİN VE DOĞRU OLDUĞUNDAN EMİN OLUN *****
			_client.BaseAddress = new Uri("https://localhost:7094/api/");
		}
		public async Task<IActionResult> Index()
		{
			//json formatında bunları al deserialize et 
			//istek atma işlemi istek atma linki
			//https://localhost:7094; API'nin çalıştığı base url adresidir
			
			//_client.BaseAddress = new Uri("https://localhost:7094/api/");
			var values = await _client.GetFromJsonAsync<List<ResultAboutDto>>("abouts");
			return View(values);
		}

		public async Task<ActionResult> DeleteAbout(int id)
		{
			await _client.DeleteAsync($"abouts /{id}");
			return RedirectToAction(nameof(Index));  
		}
		//GET methottur bu metod sayfayı açar sadece boş bir formu kullanıcıya gösterir paramtreye gerek yok sayfayı açıyoruz  sadece html formu bir sayfa döndürüyor
		public IActionResult CreateAbout()
		{
			return View();	
		}

		[HttpPost]
		public async Task<IActionResult> CreateAbout(CreateAboutDto createAboutDto)
		{
			await _client.PostAsJsonAsync("abouts", createAboutDto);
			return RedirectToAction(nameof(Index));
		}

		public async Task<IActionResult> UpdateAbout(int id)
		{
			var values = await _client.GetFromJsonAsync<UpdateAboutDto>($"abouts/{id}");
			return View(values);
		}

		[HttpPost] public async Task<IActionResult> UpdateAbout(UpdateAboutDto updateAboutDto)
		{
			await _client.PutAsJsonAsync("abouts", updateAboutDto);
			return RedirectToAction(nameof(Index));
		}

	}
}
