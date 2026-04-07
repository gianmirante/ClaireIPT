using Domain.Models;

namespace Domain.Commands
{
    public interface IDeleteMenuCommand
    {
        void Execute(Menu menu);
    }
}