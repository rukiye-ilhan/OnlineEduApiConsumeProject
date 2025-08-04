using OnlineEdu.Business.Abstract;
using OnlineEdu.DataAccess.Abstract;
using OnlineEdu.Entity.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnlineEdu.Business.Concrete
{
	public class CourseCategoryManager : GenericManager<CourseCategory>, ICourseCategoryService
	{
		private readonly ICourseCategoryRepository _courseCategoryRepository;

		public CourseCategoryManager(IRepository<CourseCategory> _repository,
									 ICourseCategoryRepository courseCategoryRepository) : base(_repository)
		{
			_courseCategoryRepository = courseCategoryRepository;
		}

		public void TDontShowOnHome(int id)
		{
			_courseCategoryRepository.DontShowOnHome(id);
		}

		public void TShowOnHome(int id)
		{
			_courseCategoryRepository.ShowOnHome(id);
		}
	}

}
/*
 * public class CourseCategoryManager : GenericManager<CourseCategory>, ICourseCategoryService
	{
		private readonly ICourseCategoryService _courseCategoryRepository;
		//IRepository<CourseCategory> bunu ICourseCategoryRepository ile değiştirebilirmiyiz evet miras aldığı için olursa .peki değiştirmek doğru mu 
		public CourseCategoryManager(IRepository<CourseCategory> _repository, ICourseCategoryService courseCategoryRepository = null) : base(_repository)
		{
			_courseCategoryRepository = courseCategoryRepository;
		}

		public void TDontShowHome(int id)
		{
			_courseCategoryRepository.TDontShowHome(id);
		}

		public void TShowOnHome(int id)
		{
			_courseCategoryRepository.TShowOnHome(id);
		}
	}
 * 
 */