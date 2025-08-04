using OnlineEdu.WepUI.DTOs.BlogDtos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnlineEdu.WepUI.DTOs.BlogCategoryDtos
{
	public class CreateBlogCategoryDto
	{
		//public int BlogCategoryId { get; set; }
		public string Name { get; set; }
		public List<object> Blogs { get; set; } = new List<object>();
		//public List<ResultBlogDto> Blogs { get; set; }
	}
}
