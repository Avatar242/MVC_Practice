using System;
using System.Collections.Generic;
using System.Linq;
using System.Data.Entity; // Necesario para Include, aunque aquí proyectamos manual
using VHS.DTO;

namespace VHS.Data.Repositories
{
    public class PeliculaRepository
    {
        public List<PeliculaDTO> Listar()
        {
            using (var db = new VHS_Rental_DBEntities())
            {
                // JOIN implícito en LINQ para traer el nombre del género
                var query = from p in db.Peliculas
                            join g in db.Generos on p.GeneroId equals g.Id
                            where p.Activo
                            select new PeliculaDTO
                            {
                                Id = p.Id,
                                Titulo = p.Titulo,
                                Director = p.Director,
                                GeneroId = p.GeneroId,
                                NombreGenero = g.Nombre, // Aplanamos la relación
                                PrecioAlquiler = p.PrecioAlquiler,
                                Stock = p.Stock,
                                FechaIngreso = p.FechaIngreso,
                                Activo = p.Activo
                            };

                return query.ToList();
            }
        }

        public PeliculaDTO ObtenerPorId(int id)
        {
            using (var db = new VHS_Rental_DBEntities())
            {
                var p = db.Peliculas.Find(id);
                if (p == null) return null;

                // Mapeo manual (Unitario)
                return new PeliculaDTO
                {
                    Id = p.Id,
                    Titulo = p.Titulo,
                    Director = p.Director,
                    GeneroId = p.GeneroId,
                    PrecioAlquiler = p.PrecioAlquiler,
                    Stock = p.Stock,
                    FechaIngreso = p.FechaIngreso,
                    Activo = p.Activo
                };
            }
        }

        public void Guardar(PeliculaDTO dto)
        {
            using (var db = new VHS_Rental_DBEntities())
            {
                if (dto.Id == 0) // INSERT
                {
                    var entidad = new Peliculas
                    {
                        Titulo = dto.Titulo,
                        Director = dto.Director,
                        GeneroId = dto.GeneroId,
                        PrecioAlquiler = dto.PrecioAlquiler,
                        Stock = dto.Stock,
                        FechaIngreso = DateTime.Now,
                        Activo = true
                    };
                    db.Peliculas.Add(entidad);
                }
                else // UPDATE
                {
                    var entidad = db.Peliculas.Find(dto.Id);
                    if (entidad != null)
                    {
                        entidad.Titulo = dto.Titulo;
                        entidad.Director = dto.Director;
                        entidad.GeneroId = dto.GeneroId;
                        entidad.PrecioAlquiler = dto.PrecioAlquiler;
                        entidad.Stock = dto.Stock;
                        // No tocamos FechaIngreso ni Activo en edición normal
                    }
                }
                db.SaveChanges();
            }
        }

        public void Eliminar(int id) // Soft Delete
        {
            using (var db = new VHS_Rental_DBEntities())
            {
                var p = db.Peliculas.Find(id);
                if (p != null)
                {
                    p.Activo = false;
                    db.SaveChanges();
                }
            }
        }

        // Verificación de existencia por Título (para validación de negocio)
        public bool ExisteTitulo(string titulo, int idExcluir = 0)
        {
            using (var db = new VHS_Rental_DBEntities())
            {
                return db.Peliculas.Any(p => p.Titulo == titulo && p.Id != idExcluir && p.Activo);
            }
        }
    }
}