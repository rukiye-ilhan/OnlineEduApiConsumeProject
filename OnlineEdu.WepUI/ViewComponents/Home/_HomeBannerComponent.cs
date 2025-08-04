using Microsoft.AspNetCore.Mvc;
using OnlineEdu.WepUI.DTOs.BannerDtos;
using OnlineEdu.WepUI.Helpers;
using System.Net.Http.Json;

namespace OnlineEdu.WepUI.ViewComponents.Home
{
	public class _HomeBannerComponent: ViewComponent
	{
		private readonly HttpClient _client = HttpClientInstance.CreateClient();
		public async Task<IViewComponentResult> InvokeAsync()
		{
			var values = await _client.GetFromJsonAsync<List<ResultBannerDto>>("banners");
			return View(values);	
		}
	}
}
