using Microsoft.AspNetCore.Mvc;
using OnlineEdu.WepUI.DTOs.BannerDtos;
using OnlineEdu.WepUI.DTOs.BlogCategoryDtos;
using OnlineEdu.WepUI.Helpers;
using OnlineEdu.WepUI.Validators;

namespace OnlineEdu.WepUI.Areas.Admin.Controllers
{
	[Area("Admin")]
	[Route("[area]/[controller]/[action]/{id?}")]
	public class BlogCategoryController : Controller
	{
		private readonly HttpClient _client = HttpClientInstance.CreateClient();
		public async Task<IActionResult> Index()
		{
			var values = await _client.GetFromJsonAsync<List<ResultBlogCategoryDto>>("blogcategories");
			return View(values);
		}
		public async Task<IActionResult> DeleteBlogCategory(int id)
		{
			await _client.DeleteAsync($"blogcategories/{id}");
			return RedirectToAction(nameof(Index));
		}
		public IActionResult CreateBlogCategory()
		{
			return View();
		}
		[HttpPost]
		public async Task<IActionResult> CreateBlogCategory(CreateBlogCategoryDto createBlogCategoryDto)
		{
			var validator = new BlogCategoryValidator();
			var result = await validator.ValidateAsync(createBlogCategoryDto);
			if (!result.IsValid)
			{
				ModelState.Clear();
				foreach(var x in result.Errors)
				{
					ModelState.AddModelError(x.PropertyName, x.ErrorMessage);
				}
				return View();
			}
			await _client.PostAsJsonAsync("blogcategories", createBlogCategoryDto);
			return RedirectToAction(nameof(Index));
		}

		

		public async Task<IActionResult> UpdateBanner(int id)
		{
			var value = await _client.GetFromJsonAsync<UpdateBlogCategoryDto>($"blogcategories/{id}");
			//View(value) view'e modle oalrak value nesensini gönderiyor.bu sayede view tarafında @model UpdateBannerDto şeklinde kullanabilirsinİ
			//Yani API'DEN aldığın banner verisini UpdateBanner view'ine gönderiyor
			return View(value);
		}

		[HttpPost]
		public async Task<IActionResult> UpdateBlogCategory(UpdateBlogCategoryDto updateBlogCategoryDto)
		{
			await _client.PutAsJsonAsync("blogcategories", updateBlogCategoryDto);
			return RedirectToAction(nameof(Index));
		}
	}
}
