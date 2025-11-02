using AgendaApi.Models;
using Microsoft.EntityFrameworkCore;

namespace AgendaApi.Data;

public class AppDbContext : DbContext
{
  public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }
  public DbSet<Contact> Contacts => Set<Contact>();
  public DbSet<User> Users => Set<User>();
}