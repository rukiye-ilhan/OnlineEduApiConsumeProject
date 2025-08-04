using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnlineEdu.Entity.Entities
{
	public class CourseRegister
	{
		//StudentId ile her öğrenci farklı bir kursa kaydolabilir CourseId ile Bunun ilişkisini kurabilmemiz için
		/// <summary>
		/// /Course register liste formtatında hem AppUserda hem Course de vermemiz gerekiyor
		/// </summary>
		public int CourseRegisterId  { get; set; }
		public int AppUserId { get; set; }//TeacherId'de olduğu gibi burayıda AppUserId olarak değiştiridk migration çalıştırıdğımızda nasıl yapmka istiyorısa öyle yaptık
		public AppUser AppUser { get; set; }
		public int CourseId { get; set; }
		public Course Course { get; set; }
	}
}
