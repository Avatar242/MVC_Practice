using System;
using System.Collections.Generic;
using VHS.Data.Repositories; // Referencia a DATA
using VHS.DTO;               // Referencia a DTO

namespace VHS.Business
{
    // Implementamos IDisposable como solicitaste en el roadmap
    public class PeliculaBusiness : IDisposable
    {
        // Instanciamos el repositorio privado
        private PeliculaRepository _repository;

        public PeliculaBusiness()
        {
            _repository = new PeliculaRepository();
        }

        public List<PeliculaDTO> Listar()
        {
            return _repository.Listar();
        }

        public PeliculaDTO Obtener(int id)
        {
            return _repository.ObtenerPorId(id);
        }

        public void Guardar(PeliculaDTO pelicula)
        {
            // REGLA DE NEGOCIO 4.1.1: Validar duplicados
            // Si es nueva (Id 0) o edición, verificamos que el título no exista ya.
            // (El método ExisteTitulo lo creamos en el repositorio en el paso anterior)

            bool existe = _repository.ExisteTitulo(pelicula.Titulo, pelicula.Id);

            if (existe)
            {
                throw new Exception("Ya existe una película registrada con ese título.");
            }

            // Validaciones extra de negocio
            if (pelicula.PrecioAlquiler < 0)
                throw new Exception("El precio no puede ser negativo.");

            if (pelicula.Stock < 0)
                throw new Exception("El stock inicial no puede ser negativo.");

            _repository.Guardar(pelicula);
        }

        public void Eliminar(int id)
        {
            // Podríamos agregar validaciones aquí (ej: no borrar si tiene arriendos activos)
            _repository.Eliminar(id);
        }

        public void Dispose()
        {
            // Como nuestro Repositorio crea y destruye el contexto en cada método (using),
            // no hay recursos abiertos que liberar aquí.
            // Pero mantenemos la firma para cumplir el contrato o por si a futuro
            // inyectamos el contexto.
            _repository = null;
        }
    }
}