using System;
using System.Collections.Generic;
using System.Data.Entity.Core.Objects; // Para ObjectParameter (OUTPUT)
using System.Linq;
using VHS.DTO;

namespace VHS.Data.Repositories
{
    public class ArriendoRepository
    {
        // Llama al SP unitario
        public int GenerarArriendoUnitario(int clienteId, int peliculaId)
        {
            using (var db = new VHS_Rental_DBEntities())
            {
                // Parámetro de salida para capturar el ID generado
                ObjectParameter nuevoIdParam = new ObjectParameter("NuevoArriendoId", typeof(int));

                // Ejecutamos el SP mapeado
                db.sp_GenerarArriendoUnitario(clienteId, peliculaId, nuevoIdParam);

                // Retornamos el valor capturado
                return Convert.ToInt32(nuevoIdParam.Value);
            }
        }

        public List<DetalleArriendoDTO> ListarPendientes()
        {
            using (var db = new VHS_Rental_DBEntities())
            {
                // Usamos sintaxis de método (Lambdas) con Include para ver si el error es de sintaxis SQL generada
                // Ojo: Esto requiere que tengas las Propiedades de Navegación en tu modelo EDMX
                // (Arriendo tiene DetalleArriendo, Arriendo tiene Cliente, Detalle tiene Pelicula)

                // Si prefieres mantener el JOIN manual (que es más seguro si el modelo de navegación falla):
                var query = from d in db.DetalleArriendo
                            join a in db.Arriendos on d.ArriendoId equals a.Id
                            join c in db.Clientes on a.ClienteId equals c.Id
                            join p in db.Peliculas on d.PeliculaId equals p.Id
                            where d.FechaDevolucion == null
                            select new
                            {
                                // Proyección anónima primero para evitar errores de constructor
                                d.Id,
                                a.FechaArriendo,
                                p.Titulo,
                                d.PrecioUnitario,
                                NombreCompleto = c.Nombre + " " + c.Apellido
                            };

                // Materializamos la consulta (Ejecutamos SQL) y luego convertimos a DTO en memoria
                var resultados = query.ToList();

                return resultados.Select(x => new DetalleArriendoDTO
                {
                    Id = x.Id,
                    FechaArriendo = x.FechaArriendo, // Asegúrate que sea DateTime y no DateTime?
                    TituloPelicula = x.Titulo,
                    PrecioUnitario = x.PrecioUnitario,
                    NombreCliente = x.NombreCompleto
                }).ToList();
            }
        }


        public bool VerificarStock(int peliculaId)
        {
            using (var db = new VHS_Rental_DBEntities())
            {
                // El SP devuelve una colección de enteros (stock actual)
                var resultado = db.sp_VerificarStock(peliculaId).FirstOrDefault();

                // Si es nulo o <= 0, no hay stock
                return (resultado.HasValue && resultado.Value > 0);
            }
        }

        public void DevolverPelicula(int detalleId)
        {
            using (var db = new VHS_Rental_DBEntities())
            {
                db.sp_DevolverPelicula(detalleId);
            }
        }
    }
}