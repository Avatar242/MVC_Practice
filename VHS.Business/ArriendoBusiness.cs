using System;
using System.Collections.Generic;
using System.Linq;
using VHS.Data.Repositories;
using VHS.DTO;

namespace VHS.Business
{
    public class ArriendoBusiness : IDisposable
    {
        private ArriendoRepository _repoArriendos;
        private PeliculaRepository _repoPeliculas; // Necesitamos info de películas

        public ArriendoBusiness()
        {
            _repoArriendos = new ArriendoRepository();
            _repoPeliculas = new PeliculaRepository();
        }

        // REGLA 4.3.1: Crear Arriendo
        // Recibimos el ID del cliente y una LISTA de IDs de películas
        public void GenerarArriendo(int clienteId, List<int> peliculasIds)
        {
            if (peliculasIds == null || !peliculasIds.Any())
                throw new Exception("Debe seleccionar al menos una película.");

            // PASO 1: Validar Stock de TODAS las películas antes de empezar
            // (Regla de negocio: O se llevan todo o nada, para no hacer arriendos parciales raros)
            foreach (var peliId in peliculasIds)
            {
                bool hayStock = _repoArriendos.VerificarStock(peliId);
                if (!hayStock)
                {
                    // Buscamos el nombre para dar un error amigable
                    var peliDto = _repoPeliculas.ObtenerPorId(peliId);
                    throw new Exception($"No hay stock disponible para la película: {peliDto.Titulo}");
                }
            }

            // PASO 2: Generar Arriendos (Iterativo - Fase A)
            // Llamamos al SP por cada película.
            // Nota: En esta fase A, cada llamada genera un registro en tabla Arriendos (Cabecera).
            foreach (var peliId in peliculasIds)
            {
                _repoArriendos.GenerarArriendoUnitario(clienteId, peliId);
            }
        }

        // REGLA 4.3.3: Devolución
        public void DevolverPelicula(int detalleId)
        {
            // Aquí solo llamamos al SP que ya tiene la lógica transaccional
            _repoArriendos.DevolverPelicula(detalleId);
        }

        public List<DetalleArriendoDTO> ListarPendientes()
        {
            return _repoArriendos.ListarPendientes();
        }


        public void Dispose()
        {
            _repoArriendos = null;
            _repoPeliculas = null;
        }
    }
}