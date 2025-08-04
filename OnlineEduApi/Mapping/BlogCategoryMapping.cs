using AutoMapper;
using OnlineEdu.DTO.DTOs.BlogCategoryDtos;
using OnlineEdu.Entity.Entities;

namespace OnlineEduAPI.Mapping
{
	public class BlogCategoryMapping : Profile
	{
		public BlogCategoryMapping() 
		{
			//Blog BlogCategory olarak değiştirildi kontrol yap bu noktada
			CreateMap<CreateBlogCategoryDto, BlogCategory>().ReverseMap();
			CreateMap<UpdateBlogCategoryDto, BlogCategory>().ReverseMap();
			CreateMap<ResultBlogCategoryDto, BlogCategory>().ReverseMap();

		}
	}
}
