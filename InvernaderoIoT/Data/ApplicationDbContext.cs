using Microsoft.EntityFrameworkCore;
using InvernaderoIoT.Models; // Asegúrate de tener el modelo LecturaSensor creado

namespace InvernaderoIoT.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options) { }

        public DbSet<LecturaSensor> LecturasSensores { get; set; }
    }
}