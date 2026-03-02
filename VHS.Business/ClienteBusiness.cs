using System;
using System.Collections.Generic;
using VHS.Data.Repositories;
using VHS.DTO;

namespace VHS.Business
{
    public class ClienteBusiness : IDisposable
    {
        private ClienteRepository _repository;

        public ClienteBusiness()
        {
            _repository = new ClienteRepository();
        }

        public List<ClienteDTO> Listar()
        {
            return _repository.Listar();
        }

        public ClienteDTO Obtener(int id)
        {
            return _repository.ObtenerPorId(id);
        }

        public void Guardar(ClienteDTO cliente)
        {
            // Aquí podríamos validar DNI único si tuvieramos el método en el repo
            if (string.IsNullOrEmpty(cliente.Nombre) || string.IsNullOrEmpty(cliente.Apellido))
            {
                throw new Exception("Nombre y Apellido son obligatorios.");
            }

            _repository.Guardar(cliente);
        }

        public void Eliminar(int id)
        {
            _repository.Eliminar(id);
        }

        public void Dispose()
        {
            _repository = null;
        }
    }
}