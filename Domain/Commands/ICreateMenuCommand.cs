using Domain.Models;

namespace Domain.Commands
{
    public interface ICreateMenuCommand
    {
        void Execute(Menu menu);
    }
}