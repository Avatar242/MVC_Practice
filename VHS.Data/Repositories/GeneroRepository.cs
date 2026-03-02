using System;
using System.Collections.Generic;
using System.Linq;
using VHS.DTO; // Usamos los DTOs que definimos

namespace VHS.Data.Repositories
{
    public class GeneroRepository
    {
        // Método para listar todos los géneros activos
        public List<GeneroDTO> Listar()
        {
            using (var db = new VHS_Rental_DBEntities())
            {
                // Mapeo Manual: Entidad EF -> DTO
                return db.Generos
                    .Where(g => g.Activo)
                    .Select(g => new GeneroDTO
                    {
                        Id = g.Id,
                        Nombre = g.Nombre,
                        Activo = g.Activo
                    })
                    .ToList();
            }
        }
    }
}