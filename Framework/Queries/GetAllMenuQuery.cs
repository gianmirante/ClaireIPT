using Domain.Models;
using Domain.Queries;
using System.Collections.Generic;

namespace Framework.Queries
{
    public class GetAllMenuQuery : IGetAllMenuQuery
    {
        private readonly MenuRepository _repository;

        public GetAllMenuQuery(MenuRepository repository)
        {
            _repository = repository;
        }

        public IEnumerable<Menu> Execute()
        {
            return _repository.GetAll();
        }
    }
}