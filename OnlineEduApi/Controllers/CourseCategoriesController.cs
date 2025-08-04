using AutoMapper;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using OnlineEdu.Business.Abstract;
using OnlineEdu.DTO.DTOs.CourseCategoryDtos;
using OnlineEdu.Entity.Entities;

namespace OnlineEduAPI.Controllers
{
	[Route("api/[controller]")]
	[ApiController]
	//IGenericService<CourseCategory> bunu ICourseCategoryService  çevirebilir miyiz evet birbirlerinden miras alıyorlar
	public class CourseCategoriesController(ICourseCategoryService _courseCategoryService,IMapper _mapper) : ControllerBase
	{
		[HttpGet]
		public IActionResult Get()
		{
			var values = _courseCategoryService.TGetList();
			return Ok(values);
		}

		[HttpGet("{id}")]
		public IActionResult Get(int id)
		{
			var value = _courseCategoryService.TGetById(id);
			return Ok(value);
		}

		[HttpDelete("{id}")]

		public IActionResult Delete(int id)
		{
			_courseCategoryService.TDelete(id);
			return Ok("Hakkımızda Alanı Silindi");
		}

		[HttpPost]
		public IActionResult Create(CreateCourseCategoryDto createCourseCategoryDto)
		{
			var newValue = _mapper.Map<CourseCategory>(createCourseCategoryDto);
			_courseCategoryService.TCreate(newValue);
			return Ok(" Yeni Hakkımızda Alanı Oluşturuldu.Bütün kavrmaları en iyi şekilde aşina olucam");

		}
		[HttpPut]
		public IActionResult Update(UpdateCourseCategoryDto updateCourseCategorytDto)
		{
			var value = _mapper.Map<CourseCategory>(updateCourseCategorytDto);
			_courseCategoryService.TUpdate(value);
			return Ok("Hepsinin en iyi şekilde üstesinden gelicem .bütün kavrmalara hakim olup bir projeyi yeni başdan inşa edecek beceriyi kazanıcam.Hakkımızda Sayfası Güncellendi.");
		}

		[HttpPost("ShowOnHome/{id}")]
		public IActionResult ShowOnHome(int id)
		{
			_courseCategoryService.TDontShowOnHome(id);
			return Ok("Ana Sayfada Gösteriliyor");
		}

		[HttpPost("DontShowOnHome/{id}")]
		public IActionResult DontShowOnHome(int id)
		{
			_courseCategoryService.TDontShowOnHome(id);
			return Ok("Ana Sayfada Gösterilmiyor");
		}

		[HttpGet("GetActiveCateegories")]
		public IActionResult GetActiveCategories()
		{
			var values = _courseCategoryService.TGetFilteredList(x => x.IsShown == true);
			return Ok(values);
		}







	}
}
