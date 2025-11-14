using System;
using System.Collections.Generic;

namespace ExamenWeb.Models
{
    public enum EstadoTarea
    {
        ToDo,
        InProgress,
        Done
    }

    public enum RolMiembro
    {
        Developer,
        Tester,
        Lider
    }

    public enum NivelPrioridad
    {
        Baja,
        Media,
        Alta
    }

    public class Miembro
    {
        public int Id { get; set; }
        public string Nombres { get; set; } = string.Empty;
        public string Apellidos { get; set; } = string.Empty;
        public RolMiembro Rol { get; set; }

        public ICollection<Tarea> TareasAsignadas { get; set; } = new List<Tarea>();
    }

    public class Prioridad
    {
        public int Id { get; set; }
        public NivelPrioridad Nombre { get; set; }

        public ICollection<Tarea> Tareas { get; set; } = new List<Tarea>();
    }

    public class Tarea
    {
        public int Id { get; set; }
        public string Titulo { get; set; } = string.Empty;
        public string Descripcion { get; set; } = string.Empty;
        public DateTime FechaCreacion { get; set; }
        public EstadoTarea Estado { get; set; }

        // Relación con Miembro (responsable)
        public int IdResponsable { get; set; }
        public Miembro? Responsable { get; set; }

        // Relación con Prioridad
        public int PrioridadId { get; set; }
        public Prioridad? Prioridad { get; set; }
    }
}
