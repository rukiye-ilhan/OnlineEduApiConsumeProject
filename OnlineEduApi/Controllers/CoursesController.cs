using AutoMapper;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using OnlineEdu.Business.Abstract;
using OnlineEdu.DTO.DTOs.CourseDtos;
using OnlineEdu.Entity.Entities;

namespace OnlineEduAPI.Controllers
{
	[Route("api/[controller]")]
	[ApiController]
	//IGenericService<Course>  bunun yerine bunla ICourseService çalışmak arasında nasıl bşr fark var
	public class CoursesController(ICourseService _courseService, IMapper _mapper) : ControllerBase
	{
		[HttpGet]
		public IActionResult Get()
		{
			var values = _courseService.TGetList();
			return Ok(values);
		}

		[HttpGet("{id}")]
		public IActionResult Get(int id)
		{
			var value = _courseService.TGetById(id);
			return Ok(value);
		}

		[HttpDelete("{id}")]

		public IActionResult Delete(int id)
		{
			_courseService.TDelete(id);
			return Ok("Hakkımızda Alanı Silindi");
		}

		[HttpPost]
		public IActionResult Create(CreateCourseDto createCourseDto)
		{
			var newValue = _mapper.Map<Course>(createCourseDto);
			_courseService.TCreate(newValue);
			return Ok(" Yeni Hakkımızda Alanı Oluşturuldu.Bütün kavrmaları en iyi şekilde aşina olucam");

		}
		[HttpPut]
		public IActionResult Update(UpdateCourseDto updateCourseDto)
		{
			var value = _mapper.Map<Course>(updateCourseDto);
			_courseService.TUpdate(value);
			return Ok("Hepsinin en iyi şekilde üstesinden gelicem .bütün kavrmalara hakim olup bir projeyi yeni başdan inşa edecek beceriyi kazanıcam.Hakkımızda Sayfası Güncellendi.");
		}
		[HttpGet("ShowOnHome/{id}")]

		public IActionResult ShowOnHome(int id) 
		{
			_courseService.TShowOnHome(id);
			return Ok("Ana Sayfada Gösteriliyor");
		}
		[HttpGet("DontShowOnHome/{id}")]
		public IActionResult DontShowOnHome(int id)
		{
			_courseService.TDontShowOnHome(id);
			return Ok("Ana Sayfada Gösterilmiyor");
		}
		[HttpGet("GetActiveCourses")]
		public IActionResult GetActiveCourses()
		{
			var values = _courseService.TGetFilteredList(x => x.IsShown == true);
			return Ok(values);
		}

	}
}
