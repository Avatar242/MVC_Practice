using System;
using System.Collections.Generic;
using VHS.Data.Repositories;
using VHS.DTO;

namespace VHS.Business
{
    public class GeneroBusiness : IDisposable
    {
        private GeneroRepository _repository;

        public GeneroBusiness()
        {
            _repository = new GeneroRepository();
        }

        public List<GeneroDTO> Listar()
        {
            return _repository.Listar();
        }

        public void Dispose()
        {
            _repository = null;
        }
    }
}