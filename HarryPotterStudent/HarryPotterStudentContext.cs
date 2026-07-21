using Microsoft.EntityFrameworkCore;

public class HarryPotterStudentContext(DbContextOptions<HarryPotterStudentContext> options) : DbContext(options)
{
    public DbSet<HarryPotterStudent.Student> Student { get; set; } = default!;
}
