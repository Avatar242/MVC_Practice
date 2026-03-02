using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using VHS.Business;
using VHS.DTO;

namespace VHS.Web.Controllers
{
    public class ArriendosController : Controller
    {
        // GET: Arriendos
        public ActionResult Index()
        {
            return View();
        }

        // GET: Arriendos/CargarDatosIniciales (Para llenar Combos)
        [HttpGet]
        public JsonResult CargarDatosIniciales()
        {
            try
            {
                // Usamos 2 negocios diferentes.
                // Podríamos usar un DTO compuesto (ViewModel) para devolver todo junto.

                using (var negClientes = new ClienteBusiness())
                using (var negPeliculas = new PeliculaBusiness())
                {
                    var listaClientes = negClientes.Listar()
                        .Select(c => new { c.Id, NombreCompleto = c.Nombre + " " + c.Apellido }) // Proyección anónima para el combo
                        .ToList();

                    // Solo películas CON STOCK y ACTIVAS
                    var listaPeliculas = negPeliculas.Listar()
                        .Where(p => p.Stock > 0 && p.Activo)
                        .Select(p => new { p.Id, p.Titulo, p.Stock, p.PrecioAlquiler }) // Datos extra para la UI
                        .ToList();

                    return Json(new
                    {
                        clientes = listaClientes,
                        peliculas = listaPeliculas
                    }, JsonRequestBehavior.AllowGet);
                }
            }
            catch (Exception ex)
            {
                return Json(new { error = ex.Message }, JsonRequestBehavior.AllowGet);
            }
        }

        // POST: Arriendos/Guardar (Transacción Final)
        [HttpPost]
        public JsonResult Guardar(int clienteId, List<int> peliculasIds)
        {
            try
            {
                using (var negocio = new ArriendoBusiness())
                {
                    // Delegamos la lógica compleja al Business (Validar Stock iterativo -> SPs)
                    negocio.GenerarArriendo(clienteId, peliculasIds);

                    return Json(new { success = true, message = "Arriendo generado exitosamente." });
                }
            }
            catch (Exception ex)
            {
                // Capturamos errores de negocio (ej: "No hay stock para X")
                return Json(new { success = false, message = ex.Message });
            }
        }

        // GET: Arriendos/ListarActivos
        [HttpGet]
        public JsonResult ListarActivos()
        {
            try
            {
                using (var negocio = new ArriendoBusiness())
                {
                    var lista = negocio.ListarPendientes();
                    // Formateamos la fecha para que se vea bonita en JSON
                    var data = lista.Select(x => new {
                        x.Id,
                        x.NombreCliente,
                        x.TituloPelicula,
                        FechaArriendo = x.FechaArriendo.ToString("dd/MM/yyyy HH:mm"),
                        x.PrecioUnitario
                    });

                    return Json(new { data = data }, JsonRequestBehavior.AllowGet);
                }
            }
            catch (Exception ex)
            {
                return Json(new { error = ex.Message }, JsonRequestBehavior.AllowGet);
            }
        }

        // POST: Arriendos/Devolver
        [HttpPost]
        public JsonResult Devolver(int detalleId)
        {
            try
            {
                using (var negocio = new ArriendoBusiness())
                {
                    negocio.DevolverPelicula(detalleId); // Llama al SP
                    return Json(new { success = true, message = "Película devuelta correctamente." });
                }
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }




    }
}