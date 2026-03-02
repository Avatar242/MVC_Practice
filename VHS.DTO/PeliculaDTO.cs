using System;

namespace VHS.DTO
{
    public class PeliculaDTO
    {
        public int Id { get; set; }
        public string Titulo { get; set; }
        public string Director { get; set; }
        public int GeneroId { get; set; }

        // Propiedad extendida (No está en la tabla, pero útil para la Vista)
        public string NombreGenero { get; set; }

        public decimal PrecioAlquiler { get; set; }
        public int Stock { get; set; }
        public DateTime? FechaIngreso { get; set; }
        public bool Activo { get; set; }
    }
}