using AutoMapper;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using OnlineEdu.Business.Abstract;
using OnlineEdu.DTO.DTOs.SocialMediaDtos;
using OnlineEdu.Entity.Entities;

namespace OnlineEduAPI.Controllers
{
	[Route("api/[controller]")]
	[ApiController]
	public class SocialMediasController(IGenericService<SocialMedia> _socilaMediaService, IMapper _mapper): ControllerBase
	{
		[HttpGet]
		public IActionResult Get()
		{
			var values = _socilaMediaService.TGetList();
			return Ok(values);
		}

		[HttpGet("{id}")]
		public IActionResult Get(int id)
		{
			var value = _socilaMediaService.TGetById(id);
			return Ok(value);
		}

		[HttpDelete("{id}")]

		public IActionResult Delete(int id)
		{
			_socilaMediaService.TDelete(id);
			return Ok("Hakkımızda Alanı Silindi");
		}

		[HttpPost]
		public IActionResult Create(CreateSocialMediaDto createSocialDto)
		{
			var newValue = _mapper.Map<SocialMedia>(createSocialDto);
			_socilaMediaService.TCreate(newValue);
			return Ok(" Yeni Hakkımızda Alanı Oluşturuldu.Bütün kavrmaları en iyi şekilde aşina olucam");

		}
		[HttpPut]
		public IActionResult Update(UpdateSocialMediaDto updateSocialMediaDto)
		{
			var value = _mapper.Map<SocialMedia>(updateSocialMediaDto);
			_socilaMediaService.TUpdate(value);
			return Ok("Hepsinin en iyi şekilde üstesinden gelicem .bütün kavrmalara hakim olup bir projeyi yeni başdan inşa edecek beceriyi kazanıcam.Hakkımızda Sayfası Güncellendi.");
		}
	}
}

