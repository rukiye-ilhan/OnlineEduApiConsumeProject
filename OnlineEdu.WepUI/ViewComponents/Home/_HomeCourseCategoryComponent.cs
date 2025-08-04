using Microsoft.AspNetCore.Mvc;
using OnlineEdu.WepUI.DTOs.CourseCategoryDtos;
using OnlineEdu.WepUI.Helpers;

namespace OnlineEdu.WepUI.ViewComponents.Home
{
	public class _HomeCourseCategoryComponent: ViewComponent
	{
		private readonly HttpClient _client = HttpClientInstance.CreateClient();

		public async Task<IViewComponentResult> InvokeAsync()
		{
			var values = await _client.GetFromJsonAsync<List<ResultCourseCategoryDto>>("courseCategories");
			return View(values);
		}



	}
	
	
}
