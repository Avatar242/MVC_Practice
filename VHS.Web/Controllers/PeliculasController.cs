using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

using VHS.Business; // Referencia a Negocio
using VHS.DTO;      // Referencia a DTO

using VHS.Web.Attributes;

namespace VHS.Web.Controllers
{
    public class PeliculasController : Controller
    {
        // GET: Peliculas (La Vista Principal)
        public ActionResult Index()
        {
            return View(); // Retorna la vista vacía (esqueleto HTML)
        }

        // GET: Peliculas/Listar (API JSON para la Tabla)
        [HttpGet]
        public JsonResult Listar()
        {
            try
            {
                using (var negocio = new PeliculaBusiness())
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

        // GET: Peliculas/Obtener/5 (API JSON para Editar)
        [HttpGet]
        public JsonResult Obtener(int id)
        {
            try
            {
                using (var negocio = new PeliculaBusiness())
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

        // POST: Peliculas/Guardar (API JSON para Crear/Editar)
        [HttpPost]
        [AjaxValidateAntiForgeryToken]
        public JsonResult Guardar(PeliculaDTO pelicula)
        {
            try
            {
                using (var negocio = new PeliculaBusiness())
                {
                    negocio.Guardar(pelicula);
                    return Json(new { success = true, message = "Guardado correctamente" });
                }
            }
            catch (Exception ex)
            {
                // Devolvemos el mensaje de error de negocio (ej: "Título duplicado")
                return Json(new { success = false, message = ex.Message });
            }
        }

        // POST: Peliculas/Eliminar/5 (API JSON para Soft Delete)
        [HttpPost]
        [AjaxValidateAntiForgeryToken]
        public JsonResult Eliminar(int id)
        {
            try
            {
                using (var negocio = new PeliculaBusiness())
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

        // Método auxiliar para cargar el combo de Géneros
        [HttpGet]
        public JsonResult ListarGeneros()
        {
            try
            {
                using (var negocio = new GeneroBusiness())
                {
                    var lista = negocio.Listar();
                    return Json(lista, JsonRequestBehavior.AllowGet);
                }
            }
            catch (Exception ex)
            {
                return Json(new { error = ex.Message }, JsonRequestBehavior.AllowGet);
            }
        }
    }
}