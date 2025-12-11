using lab1.Api.Models;
using Microsoft.EntityFrameworkCore;
using System.Reflection;

namespace lab1.Api.Data;

public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : DbContext(options)
{
    public DbSet<Employee> Employees { get; set; } = default!;

}
