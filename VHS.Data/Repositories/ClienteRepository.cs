using System;
using System.Collections.Generic;
using System.Linq;
using System.Data.Entity; // Necesario para Include, aunque aquí proyectamos manual
using VHS.DTO;

namespace VHS.Data.Repositories
{
    public class ClienteRepository
    {
        public List<ClienteDTO> Listar()
        {
            using (var db = new VHS_Rental_DBEntities())
            {
                var query = from c in db.Clientes
                            select new ClienteDTO
                            {
                                Id = c.Id,
                                Nombre = c.Nombre,
                                Apellido = c.Apellido,
                                DNI = c.DNI,
                                Telefono = c.Telefono,
                                Email = c.Email,
                                FechaRegistro = c.FechaRegistro
                            };
                return query.ToList();
            }
        }

        public ClienteDTO ObtenerPorId(int id)
        {
            using (var db = new VHS_Rental_DBEntities())
            {
                var c = db.Clientes.Find(id);
                if (c == null) return null;

                // Mapeo manual (Unitario)
                return new ClienteDTO
                {
                    Id = c.Id,
                    Nombre = c.Nombre,
                    Apellido = c.Apellido,
                    DNI = c.DNI,
                    Telefono = c.Telefono,
                    Email = c.Email,
                    FechaRegistro = c.FechaRegistro
                };
            }
        }

        public void Guardar(ClienteDTO dto)
        {
            using (var db = new VHS_Rental_DBEntities())
            {
                Clientes c;
                if (dto.Id == 0)
                {
                    // Nuevo cliente
                    c = new Clientes
                    {
                        Nombre = dto.Nombre,
                        Apellido = dto.Apellido,
                        DNI = dto.DNI,
                        Telefono = dto.Telefono,
                        Email = dto.Email,
                        FechaRegistro = DateTime.Now
                    };
                    db.Clientes.Add(c);
                }
                else
                {
                    // Edición de cliente existente
                    c = db.Clientes.Find(dto.Id);

                    if (c != null) // <--- VALIDACIÓN IMPORTANTE
                    {
                        c.Nombre = dto.Nombre;
                        c.Apellido = dto.Apellido;
                        c.DNI = dto.DNI;
                        c.Telefono = dto.Telefono;
                        c.Email = dto.Email;
                    }
                }
                db.SaveChanges();
            }
        }

        public void Eliminar(int id)
        {
            using (var db = new VHS_Rental_DBEntities())
            {
                var c = db.Clientes.Find(id);
                if (c != null)
                {
                    db.Clientes.Remove(c);
                    db.SaveChanges();
                }
            }

        }





    }
}
