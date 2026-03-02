using System;
using System.Collections.Generic;

namespace VHS.DTO
{
    public class ArriendoDTO
    {
        public int Id { get; set; }
        public int ClienteId { get; set; }
        public string NombreCliente { get; set; } // Útil para listados
        public DateTime FechaArriendo { get; set; }

        // Lista de detalles (para cuando queramos ver qué arrendó)
        public List<DetalleArriendoDTO> Detalles { get; set; }

        public ArriendoDTO()
        {
            Detalles = new List<DetalleArriendoDTO>();
        }
    }
}