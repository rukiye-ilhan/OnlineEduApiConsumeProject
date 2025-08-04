using OnlineEdu.Business.Abstract;
using OnlineEdu.Business.Concrete;
using OnlineEdu.DataAccess.Abstract;
using OnlineEdu.DataAccess.Concrete;
using OnlineEdu.DataAccess.Repositories;

namespace OnlineEduAPI.Extensions
{
	public static class ServiceExtensions
	{
		//Extensions metotlar genelde Add ile başlar
		public static void AddServiceExtensions(this IServiceCollection services) 
		{
			//	Altaki builder ile başlayan ifadeleri program.cs içinden aldım ancak burda builder ile çalışmayacak 
			services.AddScoped(typeof(IRepository<>), typeof(GenericRepository<>));
			services.AddScoped(typeof(IGenericService<>), typeof(GenericManager<>));
			services.AddScoped<IBlogRepository, BlogRepository>();
			services.AddScoped<IBlogService, BlogManager>();

			services.AddScoped<ICourseCategoryRepository, CourseCategoryRepository>();
			services.AddScoped<ICourseCategoryService, CourseCategoryManager>();

			services.AddScoped<ICourseRepository, CourseRepository>();
			services.AddScoped<ICourseService, CourseManager>();
		}
	}
}
