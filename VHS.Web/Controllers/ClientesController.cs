using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using VHS.Business; // Capa de Negocio
using VHS.DTO;      // DTOs

namespace VHS.Web.Controllers
{
    public class ClientesController : Controller
    {
        // GET: Clientes (Vista Principal)
        public ActionResult Index()
        {
            return View();
        }

        // GET: Clientes/Listar (API JSON)
        [HttpGet]
        public JsonResult Listar()
        {
            try
            {
                using (var negocio = new ClienteBusiness())
                {
                    var lista = negocio.Listar();
                    return Json(new { data = lista }, JsonRequestBehavior.AllowGet);
                }
            }
            catch (Exception ex)
            {
                return Json(new { error = ex.Message }, JsonRequestBehavior.AllowGet);
            }
        }

        // GET: Clientes/Obtener/5 (API JSON para Editar)
        [HttpGet]
        public JsonResult Obtener(int id)
        {
            try
            {
                using (var negocio = new ClienteBusiness())
                {
                    var dto = negocio.Obtener(id);
                    return Json(dto, JsonRequestBehavior.AllowGet);
                }
            }
            catch (Exception ex)
            {
                return Json(new { error = ex.Message }, JsonRequestBehavior.AllowGet);
            }
        }

        // POST: Clientes/Guardar (Crear/Editar)
        [HttpPost]
        public JsonResult Guardar(ClienteDTO cliente)
        {
            try
            {
                using (var negocio = new ClienteBusiness())
                {
                    negocio.Guardar(cliente);
                    return Json(new { success = true, message = "Guardado correctamente" });
                }
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        // POST: Clientes/Eliminar/5 (Hard Delete por ahora, según repo)
        [HttpPost]
        public JsonResult Eliminar(int id)
        {
            try
            {
                using (var negocio = new ClienteBusiness())
                {
                    negocio.Eliminar(id);
                    return Json(new { success = true, message = "Eliminado correctamente" });
                }
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }
    }
}