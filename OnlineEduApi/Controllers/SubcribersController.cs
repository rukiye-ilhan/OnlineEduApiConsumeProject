using AutoMapper;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using OnlineEdu.Business.Abstract;
using OnlineEdu.DTO.DTOs.SubscribersDtos;
using OnlineEdu.Entity.Entities;

namespace OnlineEduAPI.Controllers
{
	[Route("api/[controller]")]
	[ApiController]
	public class SubcribersController(IGenericService<Subscriber> _subscriberService, IMapper _mapper) : ControllerBase
	{
		[HttpGet]
		public IActionResult Get()
		{
			var values = _subscriberService.TGetList();
			return Ok(values);
		}

		[HttpGet("{id}")]
		public IActionResult Get(int id)
		{
			var value = _subscriberService.TGetById(id);
			return Ok(value);
		}

		[HttpDelete("{id}")]

		public IActionResult Delete(int id)
		{
			_subscriberService.TDelete(id);
			return Ok("Hakkımızda Alanı Silindi");
		}

		[HttpPost]
		public IActionResult Create(CreateSubscriberDto createSubscriberDto)
		{
			var newValue = _mapper.Map<Subscriber>(createSubscriberDto);
			_subscriberService.TCreate(newValue);
			return Ok(" Yeni Hakkımızda Alanı Oluşturuldu.Bütün kavrmaları en iyi şekilde aşina olucam");

		}
		[HttpPut]
		public IActionResult Update(UpdateSubscriberDto updateSubscriberDto)
		{
			var value = _mapper.Map<Subscriber>(updateSubscriberDto);
			_subscriberService.TUpdate(value);
			return Ok("Hepsinin en iyi şekilde üstesinden gelicem .bütün kavrmalara hakim olup bir projeyi yeni başdan inşa edecek beceriyi kazanıcam.Hakkımızda Sayfası Güncellendi.");
		}
	}
}
