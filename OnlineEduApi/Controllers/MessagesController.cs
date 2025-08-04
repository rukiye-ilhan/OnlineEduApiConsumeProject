using AutoMapper;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using OnlineEdu.Business.Abstract;
//using OnlineEdu.DTO.DTOs.AboutDtos;
using OnlineEdu.DTO.DTOs.MessageDtos;
using OnlineEdu.Entity.Entities;
namespace OnlineEduAPI.Controllers
{
	[Route("api/[controller]")]
	[ApiController]
	public class MessagesController(IGenericService<Message> _messageService, IMapper _mapper) : ControllerBase
	{
		[HttpGet]
		public IActionResult Get()
		{
			var values = _messageService.TGetList();
			return Ok(values);
		}

		[HttpGet("{id}")]
		public IActionResult Get(int id)
		{
			var value = _messageService.TGetById(id);
			return Ok(value);
		}

		[HttpDelete("{id}")]

		public IActionResult Delete(int id)
		{
			_messageService.TDelete(id);
			return Ok("Hakkımızda Alanı Silindi");
		}

		[HttpPost]
		public IActionResult Create(CreateMessageDto createMessageDto)
		{
			var newValue = _mapper.Map<Message>(createMessageDto);
			_messageService.TCreate(newValue);
			return Ok(" Yeni Hakkımızda Alanı Oluşturuldu.Bütün kavrmaları en iyi şekilde aşina olucam");

		}
		[HttpPut]
		public IActionResult Update(UpdateMessageDto updateMessageDto)
		{
			var value = _mapper.Map<Message>(updateMessageDto);
			_messageService.TUpdate(value);
			return Ok("Hepsinin en iyi şekilde üstesinden gelicem .bütün kavrmalara hakim olup bir projeyi yeni başdan inşa edecek beceriyi kazanıcam.Hakkımızda Sayfası Güncellendi.");
		}
	}
}
