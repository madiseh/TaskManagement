using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TaskManagement.Domain.Entities;
using TaskManagement.Domain.Enums;

namespace TaskManagement.Persistence.Configurations;

public sealed class TaskItemConfiguration: IEntityTypeConfiguration<TaskItem> {
    public void Configure(EntityTypeBuilder<TaskItem> b) {
        b.ToTable("Tasks");
        b.HasKey(x => x.Id);
        b.Property(x => x.Title).HasMaxLength(150).IsRequired();
        b.Property(x => x.Description).HasMaxLength(2000);
        b.Property(x => x.Priority).HasConversion<int>();
        b.HasIndex(x => new {
            x.IsCompleted, x.DueDate
        });
        var today = new DateTime(2026, 7, 14, 0, 0, 0, DateTimeKind.Utc);
        b.HasData(Enumerable.Range(1, 10).Select(i => Seed(i, today)));
    }
    private static object Seed(int i, DateTime today) => new {
        Id = Guid.Parse($"00000000-0000-0000-0000-{i:000000000000}"), Title = $"Sample task {i}", Description = $"Seeded task number {i}", DueDate = today.AddDays(i), Priority = (TaskPriority)((i - 1) %4 + 1), IsCompleted = i<= 3, CreatedAt = today.AddDays(-i)
    };
}
