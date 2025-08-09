using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using PrivateTodoList.Models;

namespace PrivateTodoList.Data
{
    public class TareasDb : IdentityDbContext
    {

        public TareasDb(DbContextOptions<TareasDb> options) : base(options) { }
        public DbSet<Tarea> Tareas { get; set; } = null!;
    }
}
