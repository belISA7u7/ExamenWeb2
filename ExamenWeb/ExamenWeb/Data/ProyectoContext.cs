using Microsoft.EntityFrameworkCore;
using ExamenWeb.Models;
using System;

namespace ExamenWeb.Data
{
    public class ProyectoContext : DbContext
    {
        public ProyectoContext(DbContextOptions<ProyectoContext> options) : base(options)
        {
        }

        public DbSet<Tarea> Tareas => Set<Tarea>();
        public DbSet<Miembro> Miembros => Set<Miembro>();
        public DbSet<Prioridad> Prioridades => Set<Prioridad>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Miembro>().HasData(
                new Miembro { Id = 1, Nombres = "Juan", Apellidos = "Pérez", Rol = RolMiembro.Developer },
                new Miembro { Id = 2, Nombres = "Ana", Apellidos = "Gómez", Rol = RolMiembro.Tester },
                new Miembro { Id = 3, Nombres = "Luis", Apellidos = "Lopez", Rol = RolMiembro.Lider }
            );

            modelBuilder.Entity<Prioridad>().HasData(
                new Prioridad { Id = 1, Nombre = NivelPrioridad.Baja },
                new Prioridad { Id = 2, Nombre = NivelPrioridad.Media },
                new Prioridad { Id = 3, Nombre = NivelPrioridad.Alta }
            );

            modelBuilder.Entity<Tarea>().HasData(
                new Tarea
                {
                    Id = 1,
                    Titulo = "Configurar repositorio",
                    Descripcion = "Crear repositorio Git inicial del proyecto",
                    FechaCreacion = DateTime.UtcNow.AddDays(-5),
                    Estado = EstadoTarea.ToDo,
                    IdResponsable = 1,
                    PrioridadId = 2
                },
                new Tarea
                {
                    Id = 2,
                    Titulo = "Implementar API",
                    Descripcion = "Crear endpoints básicos de tareas",
                    FechaCreacion = DateTime.UtcNow.AddDays(-3),
                    Estado = EstadoTarea.InProgress,
                    IdResponsable = 3,
                    PrioridadId = 3
                },
                new Tarea
                {
                    Id = 3,
                    Titulo = "Pruebas iniciales",
                    Descripcion = "Ejecutar pruebas unitarias",
                    FechaCreacion = DateTime.UtcNow.AddDays(-1),
                    Estado = EstadoTarea.ToDo,
                    IdResponsable = 2,
                    PrioridadId = 1
                }
            );
        }
    }
}
