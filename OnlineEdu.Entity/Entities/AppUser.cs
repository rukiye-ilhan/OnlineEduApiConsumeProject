using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Data.Common;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnlineEdu.Entity.Entities
{
	public class AppUser : IdentityUser<int>
	{
		//Ad SOyad alanı zorunlu oslun ama ImagUrl alanı zorunlu olmasın
		public string FirstName { get; set; }
		public string lastName { get; set; }
		public string ImageUrl { get; set; }
		//Bir kullanıcının bşrden fazla kursla ilişkisi olabilir
		public List<Course> Courses { get; set; }
		public List<CourseRegister> CourseRegisters { get; set; }
		
	}
}
