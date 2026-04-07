using Domain.Models;
using Framework;
using System;

public class MenuService
{
    private readonly MenuDbContext _context;

    public MenuService(MenuDbContext context)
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
        var data = _context.Menu.Find(id);

        if (data != null)
        {
            _context.Menu.Remove(data);
            _context.SaveChanges();
        }
    }
}