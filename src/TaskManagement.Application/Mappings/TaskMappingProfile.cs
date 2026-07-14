using AutoMapper;
using TaskManagement.Application.DTOs;
using TaskManagement.Domain.Entities;

namespace TaskManagement.Application.Mappings;

public sealed class TaskMappingProfile: Profile {
    public TaskMappingProfile() => CreateMap<TaskItem, TaskDto>();
}
