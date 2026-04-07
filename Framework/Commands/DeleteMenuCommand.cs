using Domain.Commands;
using Domain.Models;


namespace Framework.Commands
{
    public class DeleteMenuCommand : IDeleteMenuCommand
    {
        private readonly MenuRepository _repository;

        public DeleteMenuCommand(MenuRepository repository)
        {
            _repository = repository;
        }

        public void Execute(Menu menu)
        {
            _repository.Delete(menu.Id);
        }
    }
}