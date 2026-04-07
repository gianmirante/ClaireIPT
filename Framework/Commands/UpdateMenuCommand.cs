using Domain.Commands;
using Domain.Models;

namespace Framework.Commands
{
    public class UpdateMenuCommand : IUpdateMenuCommand
    {
        private readonly MenuRepository _repository;

        public UpdateMenuCommand(MenuRepository repository)
        {
            _repository = repository;
        }

        public void Execute(Menu menu)
        {
            _repository.Update(menu);
        }
    }
}