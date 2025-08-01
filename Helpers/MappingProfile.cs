using AutoMapper;
using TaskHub.Models.Entities;
using TaskHub.Models.DTOs;
namespace TaskHub.Helpers
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            CreateMap<UserDTO, User>();
            CreateMap<TaskItemDTO, TaskItem>();
        }
    }
}
