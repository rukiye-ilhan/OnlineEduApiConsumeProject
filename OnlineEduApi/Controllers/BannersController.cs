using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using OnlineEdu.Business.Abstract;
using OnlineEdu.Entity.Entities;
using AutoMapper;
using OnlineEdu.DTO.DTOs.BannerDtos;

namespace OnlineEduAPI.Controllers
{
	[Route("api/[controller]")]
	[ApiController]
	public class BannersController(IGenericService<Banner> _bannerService,IMapper _mapper) : ControllerBase
	{

		[HttpGet]
		public IActionResult Get()
		{
			var values = _bannerService.TGetList();
			return Ok(values);
		}

		[HttpGet("{id}")]
		public IActionResult Get(int id)
		{
			var value = _bannerService.TGetById(id);
			return Ok(value);
		}

		[HttpDelete("{id}")]

		public IActionResult Delete(int id)
		{
			_bannerService.TDelete(id);
			return Ok("Banner Alanı Silindi");
		}

		[HttpPost]
		public IActionResult Create(CreateBannerDto createBannerDto)
		{
			var newValue = _mapper.Map<Banner>(createBannerDto);
			_bannerService.TCreate(newValue);
			return Ok(" Yeni Banner Alanı Oluşturuldu.Bütün kavrmaları en iyi şekilde aşina olucam");

		}
		[HttpPut]
		public IActionResult Update(UpdateBannerDto updateBannerDto)
		{
			var value = _mapper.Map<Banner>(updateBannerDto);
			_bannerService.TUpdate(value);
			return Ok("Hepsinin en iyi şekilde üstesinden gelicem .bütün kavrmalara hakim olup bir projeyi yeni başdan inşa edecek beceriyi kazanıcam.Banner Sayfası Güncellendi.");
		}
	}
}

