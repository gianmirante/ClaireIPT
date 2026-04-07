using Domain.Models;

namespace Framework
{
    public class MenuRepository
    {
        private readonly MenuDbContext _context;

        public MenuRepository(MenuDbContext context)
        {
            _context = context;
        }

        public List<Menu> GetAll()
        {
            return _context.Menu.ToList();
        }

        public void Add(Menu model)
        {
            _context.Menu.Add(model);
            _context.SaveChanges();
        }

        public void Update(Menu model)
        {
            _context.Menu.Update(model);
            _context.SaveChanges();
        }

        public void Delete(int id)
        {
            var item = _context.Menu.Find(id);
            if (item != null)
            {
                _context.Menu.Remove(item);
                _context.SaveChanges();
            }
        }
    }
}