using Domain.Commands;
using Domain.Models;

namespace Framework.Commands
{
    public class CreateMenuCommand : ICreateMenuCommand
    {
        private readonly MenuRepository _repository;

        public CreateMenuCommand(MenuRepository repository)
        {
            _repository = repository;
        }

        public void Execute(Menu menu)
        {
            _repository.Add(menu);
        }
    }
}