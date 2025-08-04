using Microsoft.AspNetCore.Mvc;
using OnlineEdu.WepUI.DTOs.CourseCategoryDtos;
using OnlineEdu.WepUI.Helpers;

namespace OnlineEdu.WepUI.Areas.Admin.Controllers
{
	[Area("Admin")]
	[Route("[area]/[controller]/[action]/{id?}")]
	public class CourseCategoryController : Controller
	{
		private readonly HttpClient _client = HttpClientInstance.CreateClient();

		public async Task<IActionResult> Index()
		{
			var values = await _client.GetFromJsonAsync<List<ResultCourseCategoryDto>>("CourseCategories");
			return View(values);
		}

		public async Task<IActionResult> DeleteCourseCategory(int id)
		{
			await _client.DeleteAsync("CourseCategories/" + id);
			return RedirectToAction("Index");
		}

		[HttpGet]
		//Task<IActionResult> böyle olmasıyla böyle olması IActionResult  arasındaki fark nedir 
		public IActionResult CreateCourseCategory()
		{

			return View();
		}
		[HttpPost]
		public async Task<IActionResult> CreateCourseCategory(CreateCourseCategoryDto createCourseCategoryDto)
		{
			await _client.PostAsJsonAsync("CourseCategories", createCourseCategoryDto);
			return RedirectToAction("Index");
		}

		[HttpGet]
		public async Task<IActionResult> UpdateCourseCategory(int id)
		{

			var value = await _client.GetFromJsonAsync<UpdateCourseCategoryDto>("CourseCategories/" + id);
			return View(value);

		}

		[HttpPost]

		public async Task<IActionResult> UpdateCourseCategory(UpdateCourseCategoryDto updateCourseCategoryDto)
		{
			await _client.PutAsJsonAsync("CourseCategories", updateCourseCategoryDto);
			return RedirectToAction("Index");
		}

		//Consume İşlemi İçin gerekli metotolar yazılacak
		public async Task<IActionResult> ShowOnHome(int id)
		{
			// ✅ PostAsync kullanıyoruz çünkü veri değişiyor
			await _client.PostAsync($"courseCategories/ShowOnHome/{id}", null);
			return RedirectToAction("Index");
		}

		public async Task<IActionResult> DontShowOnHome(int id)
		{
			await _client.PostAsync($"courseCategories/DontShowOnHome/{id}", null);
			return RedirectToAction("Index");
		}
		

	}
}
