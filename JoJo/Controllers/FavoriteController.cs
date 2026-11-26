using JoJo.Data;
using Microsoft.AspNetCore.Mvc;

namespace JoJo.Controllers;

public class FavoriteController : Controller
{
    private readonly IRepository _repository;

    public FavoriteController(IRepository repository)
    {
        _repository = repository;
    }

    public IActionResult Index() => View(_repository.GetFavorites());

    public IActionResult Add(int id)
    {
        _repository.AddFavorite(id);
        return RedirectToAction(nameof(Index));
    }

    public IActionResult Remove(int id)
    {
        _repository.RemoveFavorite(id);
        return RedirectToAction(nameof(Index));
    }
}