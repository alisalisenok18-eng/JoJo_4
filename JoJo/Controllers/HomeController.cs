using JoJo.Data;
using JoJo.Models;
using JoJo.Services;
using JoJo.Validation;
using Microsoft.AspNetCore.Mvc;
using FluentValidation;
using FluentValidation.Results;


namespace JoJo.Controllers;

public class HomeController : Controller
{

    private readonly IValidator<Character> _characterValidator;
    private readonly CharacterService _characterService;
    private readonly IRepository _repository;

    public HomeController(
    CharacterService characterService,
    IRepository repository,
    IValidator<Character> characterValidator)
    {
        _characterService = characterService;
        _repository = repository;
        _characterValidator = characterValidator;
    }

    public async Task<IActionResult> Index(RequestIndexModel indexModel)
    {
        try
        {
            var responce = await _characterService.GetCharactersAsync(indexModel);
            return View(responce);
        }
        catch (ArgumentOutOfRangeException)
        {
            return NotFound();
        }
        catch (Exception)
        {
            return NotFound();
        }
    }

    public IActionResult Details(int id)
    {
        var isFavorite = _repository.IsFavorite(id);
        var character = _repository.GetCharacterById(id);

        if (character == null)
            return NotFound();

        var page = new FavoriteCharacterPage
        {
            IsFavorite = isFavorite,
            Character = character
        };

        return View(page);
    }

    [HttpGet]
    public IActionResult Add()
    {
        var page = new AddCharacterPage
        {
            Character = new Character(),
            ValidationAddCharacter = new ValidationAddCharacter()
        };
        return View(page);
    }

    [HttpPost]
    public IActionResult Add(Character character)
    {
        var page = new AddCharacterPage
        {
            Character = character,
            ValidationAddCharacter = new ValidationAddCharacter()
        };

        ValidateCharacter(character, page.ValidationAddCharacter);

        if (HasErrors(page.ValidationAddCharacter))
            return View(page);

        _repository.AddCharacter(character);
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public IActionResult Edit(int id)
    {
        var character = _repository.GetCharacterById(id);
        if (character == null) return NotFound();

        var page = new EditCharacterPage
        {
            Character = character,
            ValidationEditCharacter = new ValidationEditCharacter()
        };

        return View(page);
    }

    [HttpPost]
    public async Task<IActionResult> Edit(Character character)
    {
        var page = new EditCharacterPage
        {
            Character = character,
            ValidationEditCharacter = new ValidationEditCharacter()
        };

        ValidationResult result = await _characterValidator.ValidateAsync(character);

        if (!result.IsValid)
        {
            MapErrors(result, page.ValidationEditCharacter);
            return View(page);
        }

        _repository.UpdateCharacter(character);
        return RedirectToAction(nameof(Index));
    }

    private static void MapErrors(ValidationResult result, ValidationEditCharacter v)
    {
        foreach (var error in result.Errors)
        {
            switch (error.PropertyName)
            {
                case nameof(Character.Name): v.IncorrectName = error.ErrorMessage; break;
                case nameof(Character.Part): v.IncorrectPart = error.ErrorMessage; break;
                case nameof(Character.Stand): v.IncorrectStand = error.ErrorMessage; break;
                case nameof(Character.Description): v.IncorrectDescription = error.ErrorMessage; break;
                case nameof(Character.UrlPhoto): v.IncorrectUrlPhoto = error.ErrorMessage; break;
            }
        }
    }

    private static void ValidateCharacter(Character character, ValidationAddCharacter v)
    {
        if (string.IsNullOrWhiteSpace(character.Name))
            v.IncorrectName = "Имя не может быть пустым";
        else if (character.Name.Length > 100)
            v.IncorrectName = "Имя не может быть длиннее 100 символов";

        if (string.IsNullOrWhiteSpace(character.Part))
            v.IncorrectPart = "Часть не может быть пустой";
        else if (character.Part.Length > 100)
            v.IncorrectPart = "Название части не может быть длиннее 100 символов";

        if (string.IsNullOrWhiteSpace(character.Stand))
            v.IncorrectStand = "Поле «Стенд» не может быть пустым (укажите «—», если стенда нет)";
        else if (character.Stand.Length > 100)
            v.IncorrectStand = "Название стенда не может быть длиннее 100 символов";

        if (string.IsNullOrWhiteSpace(character.Description))
            v.IncorrectDescription = "Описание не может быть пустым";
        else if (character.Description.Length > 1000)
            v.IncorrectDescription = "Описание не может быть длиннее 1000 символов";

        if (string.IsNullOrWhiteSpace(character.UrlPhoto))
            v.IncorrectUrlPhoto = "Ссылка на фото не может быть пустой";
        else if (!Uri.TryCreate(character.UrlPhoto, UriKind.Absolute, out _))
            v.IncorrectUrlPhoto = "Ссылка на фото должна быть корректным URL";
    }

    private static bool HasErrors(ValidationAddCharacter v) =>
        !string.IsNullOrEmpty(v.IncorrectName) ||
        !string.IsNullOrEmpty(v.IncorrectPart) ||
        !string.IsNullOrEmpty(v.IncorrectStand) ||
        !string.IsNullOrEmpty(v.IncorrectDescription) ||
        !string.IsNullOrEmpty(v.IncorrectUrlPhoto);

    public IActionResult AddFavorite(int id)
    {
        _repository.AddFavorite(id);
        return RedirectToAction(nameof(Details), new { id });
    }

    public IActionResult RemoveFavorite(int id)
    {
        _repository.RemoveFavorite(id);
        return RedirectToAction(nameof(Details), new { id });
    }
}