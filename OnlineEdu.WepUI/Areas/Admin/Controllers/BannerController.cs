using Microsoft.AspNetCore.Mvc;
using OnlineEdu.WepUI.Helpers;
using OnlineEdu.WepUI.DTOs.BannerDtos;

namespace OnlineEdu.WepUI.Areas.Admin.Controllers
{
	//clientı api ile konuşan postacı gibi düşünebilirsin
	[Area("Admin")]
	[Route("[area]/[controller]/[action]/{id?}")]
	public class BannerController : Controller
	{
		private readonly HttpClient _client = HttpClientInstance.CreateClient();
		
		public async Task<IActionResult>  Index()
		{
			var values = await _client.GetFromJsonAsync<List<ResultBannerDto>>("banners");
			return View(values);
		}
		public async Task<IActionResult> DeleteBanner(int id)
		{
			await _client.DeleteAsync($"banners/{id}");
			return RedirectToAction(nameof(Index));
		}
		public IActionResult CreateBanner()
		{
			return View();
		}
		/*
		 * PostAsJsonAsync createBannerDro nesnesini json formatına çevirir. { "Title": "Yeni Banner", "ImageUrl": "abc.jpg" } şeklinde. ardından bu jsonu banners endpointine HTTP POST isteği olarak gönderir API'ye JSON olarak post isteği at komutudur.
		bu isteği nereye göndereceğimizi belirten endpoint yoludur _client.BaseAddress = new Uri("https://localhost:7094/api/"); şeklinde bir base address tanımlandıysa, tam URL şu olur: https://localhost:7094/api/banners
		Task<IActionResult> CretaeBanner(CreateBannerDto DTO(Data Transfer Object) türünde bir nesnedir.API'ye gönderielcek veriyi içerir 
		var createBannerDto = new CreateBannerDto {
		Title = "Yeni Banner",
		Description = "Açıklama",
		ImageUrl = "resim.jpg"
};
		Bu satır tam olarak 
		await _client.PostAsJsonAsync("banners", createBannerDto);
		createBannerDto nesnesini JSON formatına dönüştür,
		https://localhost:7094/api/banners adresine POST isteği olarak gönder
		ve işlem tamamlanana kadar bekle.
		 var response = await _client.PostAsJsonAsync("banners", createBannerDto);
		if(response.IsSuccessStatusCode)
		{
			// başarılı oldu, yönlendirme yapabiliriz
		}
		 */
		[HttpPost]
		public  async Task<IActionResult> CreateBanner(CreateBannerDto createBannerDto)
		{
			await _client.PostAsJsonAsync("banners", createBannerDto);
			return RedirectToAction(nameof(Index));
		}
		/*
		 async keywordun olması asenkron(bekleme gerektiren) işlemler ör apı çağrısı yapılacağı anlamına gelir
		Task<IActionResult> bu methodun döndüreceği sonuç bir View JsonResult Redirect gibi ASP.NET MVC 'de kullanılan IActionResult türünde olacak ama bu işlem asenkeron olduğu için TASK sarmalayacı içinde döner.
		int id url veya form üzerinden gelecek olan Bannerın ıd değeridir.
		_client. HttpClient nesnesi olup apı'ye istek atıyor
		 .GetFromJsonAsync<UpdateBannerDto>(...) apı'ye bir get isteği atıyor.dönen json verisini otomotik olarak UpdateBannerDto nesnesine dönüştürüyor
		 $"banners/{id}" → C#’ta string interpolation (değişken gömme).

			Mesela id = 5 ise bu satır banners/5 olur.

			BaseAddress tanımlı olduğu için tam URL şu şekilde olur:

			bash
			Copy
			Edit
			https://localhost:7094/api/banners/5
		 var value = Dönen UpdateBannerDto nesnesi(API'den alınan banner verileri)
		 API’ye GET isteği gönderiyor, id numaralı banner’ın verilerini alıyor ve UpdateBannerDto modeline çeviriyor.
		id parametresi ile API’den bir banner getir, JSON verisini UpdateBannerDto modeline çevir, View’e gönder.
		 */
		public async Task<IActionResult>  UpdateBanner(int id)
		{
			var value = await _client.GetFromJsonAsync<UpdateBannerDto>($"banners/{id}");
			//View(value) view'e modle oalrak value nesensini gönderiyor.bu sayede view tarafında @model UpdateBannerDto şeklinde kullanabilirsinİ
			//Yani API'DEN aldığın banner verisini UpdateBanner view'ine gönderiyor
			return View(value);
		}

		[HttpPost]
		public async Task<IActionResult> UpdateBanner(UpdateBannerDto updateBannerDto)
		{
			await _client.PutAsJsonAsync("banners", updateBannerDto);
			return RedirectToAction(nameof(Index));
		}

	}
}
