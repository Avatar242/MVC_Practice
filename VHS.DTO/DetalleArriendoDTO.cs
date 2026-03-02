using System;

namespace VHS.DTO
{
    public class DetalleArriendoDTO
    {
        public int Id { get; set; }
        public int ArriendoId { get; set; }
        public int PeliculaId { get; set; }
        public string TituloPelicula { get; set; } // Útil para listados
        public decimal PrecioUnitario { get; set; }
        public DateTime? FechaDevolucion { get; set; }

        public string NombreCliente { get; set; } // Nuevo
        public DateTime FechaArriendo { get; set; } // Nuevo
    }
}