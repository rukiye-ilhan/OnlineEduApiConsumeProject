using AutoMapper;
using Microsoft.AspNetCore.Identity;
using OnlineEdu.Entity.Entities;
using OnlineEdu.WepUI.DTOs.RoleDtos;

namespace OnlineEdu.WepUI.Services.RoleServices
{
	public class RoleService (RoleManager<AppRole> _roleManager, IMapper _mapper  ): IRoleService
	{
		public Task CreateRoleAsync(CreateRoleDto createRoleDto)
		{
			throw new NotImplementedException();
		}

		public Task DeleteRoleAsync(int id)
		{
			throw new NotImplementedException();
		}

		public Task<List<ResultRoleDto>> GetAllRoleAsync()
		{
			throw new NotImplementedException();
		}

		public Task<UpdateRoleDto> GetRoleByIdAsync(int id)
		{
			throw new NotImplementedException();
		}
	}
}
