using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using AutoMapper;
using OnlineEdu.Business.Abstract;
using OnlineEdu.Entity.Entities;
using OnlineEdu.DTO.DTOs.BlogDtos;

namespace OnlineEduAPI.Controllers

{
	[Route("api/[controller]")]
	[ApiController]

	//IGenericService<Blog> _blogService, bunu gelip sildi , IBlogService _blogService) bu kısmı ekledikten sonra mşras alıyor dediş burda saten var en baştaki kısmı sil dedi
	public class BlogsController(IMapper _mapper, IBlogService _blogService) : ControllerBase
	{
		
		[HttpGet]
		public IActionResult Get()
		{
			var values = _blogService.TGetBlogsWithCategories();  // ✅ Include kullanarak kategorileri de çek
			var blogs = _mapper.Map<List<ResultBlogDto>>(values);
			return Ok(blogs);
		}


		[HttpGet("{id}")]
		public IActionResult Get(int id)
		{
			var value = _blogService.TGetById(id);
			return Ok(value);
		}

		[HttpDelete("{id}")]

		public IActionResult Delete(int id)
		{
			_blogService.TDelete(id);
			return Ok("Hakkımızda Alanı Silindi");
		}

		[HttpPost]
		public IActionResult Create(CreateBlogDto createBlogDto)
		{
			var newValue = _mapper.Map<Blog>(createBlogDto);
			_blogService.TCreate(newValue);
			return Ok(" Yeni  Hakkımızda Alanı Oluşturuldu.Bütün kavrmaları en iyi şekilde aşina olucam");

		}
		[HttpPut]
		public IActionResult Update(UpdateBlogDto updateBlogDto)
		{
			var value = _mapper.Map<Blog>(updateBlogDto);
			_blogService.TUpdate(value);
			return Ok("Hepsinin en iyi şekilde üstesinden gelicem .bütün kavrmalara hakim olup bir projeyi yeni başdan inşa edecek beceriyi kazanıcam.Hakkımızda Sayfası Güncellendi.");
		}
	}
}
