namespace OnlineEdu.Entity.Entities
{
	public class Course
	{
		public int CourseId { get; set; }
		public string CourseName { get; set; }
		public string ImageUrl { get; set; }	
		public int CourseCategoryId { get; set; }
		public CourseCategory CourseCategory { get; set; } 
		public decimal Price { get; set; }
		public bool IsShown { get; set; }	
		//her Kursun bir eğitmeni olucak ancak her kursun tek bir eğitmeni olabilir
		public int? AppUserId {  get; set; }//?nullable olabilir //worde koyduğum migrationda hatalar aldık düzeltmek için gelip burdaki TeacherId değişkenini AppUserId olarak değiştirdik
		public AppUser AppUser { get; set; }
		//Kurslarla appuser arasında çokaçok bir ilişki kurmuş olduk
		public List<CourseRegister> CourseRegisters { get; set; }
	}
}
