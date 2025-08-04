using AutoMapper;
using Microsoft.Build.Framework.Profiler;
using OnlineEdu.Entity.Entities;
using OnlineEdu.WepUI.DTOs.RoleDtos;

namespace OnlineEdu.WepUI.Mappings
{
	public class GeneralMapping: Profile
	{
		public GeneralMapping() 
		{ 
			CreateMap<AppRole, ResultRoleDto>().ReverseMap();
		}
	}
}
