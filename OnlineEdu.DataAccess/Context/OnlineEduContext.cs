using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using OnlineEdu.Entity.Entities;

namespace OnlineEdu.DataAccess.Context
{
	//DbContexden miras alarak veri tabanıyla bağlantı kuruyoruz identity ekledeikden sonra IdentityDbCOntexden miras alıcaz en nihayetinden IdentityDbContext de DbContexden miras  alıyor.
	//IdentityUser değerini veri tabanına yansıtırken aspnetuser olarak yansıtıyor.IdentıtyRole ise aspnerroles olarak yansıtıyor
	public class OnlineEduContext: IdentityDbContext<AppUser ,AppRole, int>
	{
		public OnlineEduContext(DbContextOptions options): base(options)
		{

		}
		public DbSet<About> Abouts { get; set; }	
		public DbSet<Banner> Banners { get; set;}
		public DbSet<Blog> Blogs { get; set;}
		public DbSet<BlogCategory> BlogCategories { get; set;}	
		public DbSet<Contact> Contacts { get; set;}
		public DbSet<Course> Courses { get; set;}
		public  DbSet<CourseCategory> CourseCategories {  get; set;}
		public DbSet<Message> Messages { get; set;}
		public DbSet<SocialMedia> SocialMedias { get; set;}
		public DbSet<Subscriber> Subscribers { get; set;}
		public DbSet<Testimonial> Testimonials { get; set; }
		public DbSet<CourseRegister> CourseRegisters { get; set; }



	}
}
