using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using OnlineEdu.WepUI.DTOs.CourseCategoryDtos;
using OnlineEdu.WepUI.DTOs.CourseDtos;
using OnlineEdu.WepUI.Helpers;

namespace OnlineEdu.WepUI.Areas.Admin.Controllers
{
	[Area("Admin")]
	[Route("[area]/[controller]/[action]/{id?}")]
	public class CourseController : Controller
	{
		private readonly HttpClient _client = HttpClientInstance.CreateClient();
		//Ekleme yaparken kategorilerimizi dropdowndan çekmek istiyoruz dropdownşa verileri çekebileceğiz
		public async Task CourseCategoryDropdown ()
		{
			//ResultCourseCategoryDto bunun yerine ResultCourseDto bunu yazdığımda hata verdi x.Name kısmı neden 
			var courseCategoryList = await _client.GetFromJsonAsync<List<ResultCourseCategoryDto>>("courseCategories");
			// Burada gelen verileri terminale/loga yazalım
			foreach (var item in courseCategoryList)
			{
				Console.WriteLine($"ID: {item.CourseCategoryId}, Name: {item.Name}");
			}
			List<SelectListItem> courseCategories = (from x in courseCategoryList
													 select new SelectListItem
													 {
														 Text = x.Name,
														 Value = x.CourseCategoryId.ToString()

													 }).ToList();
			ViewBag.courseCategories = courseCategories;

}


		public async Task<IActionResult> Index()
		{
			var values = await _client.GetFromJsonAsync<List<ResultCourseDto>>("Courses");
			return View(values);
		}

		public async Task<IActionResult> DeleteCourse(int id)
		{
			await _client.DeleteAsync("Courses/" + id);
			return RedirectToAction("Index");
		}

		[HttpGet]
		//Task<IActionResult> böyle olmasıyla böyle olması IActionResult  arasındaki fark nedir 
		public async Task<IActionResult> CreateCourse()
		{
			await CourseCategoryDropdown();
			return View();
		}
		[HttpPost]
		public async Task<IActionResult> CreateCourse(CreateCourseDto createCourseDto)
		{
			await _client.PostAsJsonAsync("Courses", createCourseDto);
			return RedirectToAction("Index");
		}

		[HttpGet]
		public async Task<IActionResult> UpdateCourse(int id)
		{
			//await CourseCategoryDropdown();
			var value = await _client.GetFromJsonAsync<UpdateCourseDto>("Courses/" + id);
			return View(value);

		}

		[HttpPost]
		public async Task<IActionResult> UpdateCourse(UpdateCourseDto updateCourseDto)
		{
			/*Console.WriteLine("UpdateCourse POST METODU ÇALIŞTI");

			if (!ModelState.IsValid)
			{
				await CourseCategoryDropdown(); // Dropdowndaki ViewBag'i tekrar yükle
				return View(updateCourseDto);   // hatalı view'i geri döndür
			}*/

			await _client.PutAsJsonAsync("Courses", updateCourseDto);
			return RedirectToAction("Index");
		}
		public async Task<IActionResult> ShowOnHome(int id)
		{
			await _client.GetAsync("courses/ShowOnHome/" + id);
			return RedirectToAction("Index");
		}

		public async Task<IActionResult> DontShowOnHome(int id)
		{
			await _client.GetAsync("courses/DontShowOnHome/" + id);
			return RedirectToAction("Index");
		}

	}
}
