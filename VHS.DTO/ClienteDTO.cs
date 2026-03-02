using System;

namespace VHS.DTO
{
    public class ClienteDTO
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
        public string Apellido { get; set; }
        public string DNI { get; set; }
        public string Telefono { get; set; }
        public string Email { get; set; }
        public DateTime? FechaRegistro { get; set; }

        // Propiedad calculada útil para mostrar en combos (Juan Perez)
        public string NombreCompleto
        {
            get { return $"{Nombre} {Apellido}"; }
        }
    }
}