using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using TaskManagement.Application.Interfaces;
using TaskManagement.Persistence.Context;
using TaskManagement.Persistence.Repositories;

namespace TaskManagement.Persistence;

public static class DependencyInjection {
    public static IServiceCollection AddPersistence(this IServiceCollection s, IConfiguration c) {
        s.AddDbContext<TaskManagementDbContext>(o => o.UseSqlite(c.GetConnectionString("TaskManagement")));
        s.AddScoped(typeof(IGenericRepository<>), typeof(GenericRepository<>));
        return s;
    }
}
