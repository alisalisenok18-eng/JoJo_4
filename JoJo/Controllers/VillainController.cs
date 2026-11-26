using JoJo.Data;
using JoJo.Models;
using JoJo.Services;
using JoJo.Validation;
using Microsoft.AspNetCore.Mvc;
using FluentValidation;
using FluentValidation.Results;


namespace JoJo.Controllers;

public class VillainController : Controller
{
    private readonly IValidator<Villain> _villainValidator;
    private readonly VillainService _villainService;
    private readonly IRepository _repository;

    public VillainController(
    VillainService villainService,
    IRepository repository,
    IValidator<Villain> villainValidator)
    {
        _villainService = villainService;
        _repository = repository;
        _villainValidator = villainValidator;
    }

    public async Task<IActionResult> Index(RequestIndexModel indexModel)
    {
        try
        {
            var responce = await _villainService.GetVillainsAsync(indexModel);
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
        var villain = _repository.GetVillainById(id);
        if (villain == null) return NotFound();
        return View(villain);
    }

    [HttpGet]
    public IActionResult Add()
    {
        var page = new AddVillainPage
        {
            Villain = new Villain { DangerLevel = 5 },
            ValidationAddVillain = new ValidationAddVillain()
        };
        return View(page);
    }

    [HttpPost]
    public IActionResult Add(Villain villain)
    {
        var page = new AddVillainPage
        {
            Villain = villain,
            ValidationAddVillain = new ValidationAddVillain()
        };

        ValidateVillain(villain, page.ValidationAddVillain);

        if (HasErrors(page.ValidationAddVillain))
            return View(page);

        _repository.AddVillain(villain);
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public IActionResult Edit(int id)
    {
        var villain = _repository.GetVillainById(id);
        if (villain == null) return NotFound();

        var page = new EditVillainPage
        {
            Villain = villain,
            ValidationEditVillain = new ValidationEditVillain()
        };

        return View(page);
    }

    [HttpPost]
    public async Task<IActionResult> Edit(Villain villain)
    {
        var page = new EditVillainPage
        {
            Villain = villain,
            ValidationEditVillain = new ValidationEditVillain()
        };

        ValidationResult result = await _villainValidator.ValidateAsync(villain);

        if (!result.IsValid)
        {
            MapErrors(result, page.ValidationEditVillain);
            return View(page);
        }

        _repository.UpdateVillain(villain);
        return RedirectToAction(nameof(Index));
    }

    private static void MapErrors(ValidationResult result, ValidationEditVillain v)
    {
        foreach (var error in result.Errors)
        {
            switch (error.PropertyName)
            {
                case nameof(Villain.Name): v.IncorrectName = error.ErrorMessage; break;
                case nameof(Villain.Part): v.IncorrectPart = error.ErrorMessage; break;
                case nameof(Villain.Stand): v.IncorrectStand = error.ErrorMessage; break;
                case nameof(Villain.Description): v.IncorrectDescription = error.ErrorMessage; break;
                case nameof(Villain.UrlPhoto): v.IncorrectUrlPhoto = error.ErrorMessage; break;
                case nameof(Villain.DangerLevel): v.IncorrectDangerLevel = error.ErrorMessage; break;
            }
        }
    }

    private static void ValidateVillain(Villain villain, ValidationAddVillain v)
    {
        if (string.IsNullOrWhiteSpace(villain.Name))
            v.IncorrectName = "Имя не может быть пустым";
        else if (villain.Name.Length > 100)
            v.IncorrectName = "Имя не может быть длиннее 100 символов";

        if (string.IsNullOrWhiteSpace(villain.Part))
            v.IncorrectPart = "Часть не может быть пустой";
        else if (villain.Part.Length > 100)
            v.IncorrectPart = "Название части не может быть длиннее 100 символов";

        if (string.IsNullOrWhiteSpace(villain.Stand))
            v.IncorrectStand = "Поле «Стенд» не может быть пустым (укажите «—», если стенда нет)";
        else if (villain.Stand.Length > 100)
            v.IncorrectStand = "Название стенда не может быть длиннее 100 символов";

        if (string.IsNullOrWhiteSpace(villain.Description))
            v.IncorrectDescription = "Описание не может быть пустым";
        else if (villain.Description.Length > 1000)
            v.IncorrectDescription = "Описание не может быть длиннее 1000 символов";

        if (string.IsNullOrWhiteSpace(villain.UrlPhoto))
            v.IncorrectUrlPhoto = "Ссылка на фото не может быть пустой";
        else if (!Uri.TryCreate(villain.UrlPhoto, UriKind.Absolute, out _))
            v.IncorrectUrlPhoto = "Ссылка на фото должна быть корректным URL";

        if (villain.DangerLevel < 1 || villain.DangerLevel > 10)
            v.IncorrectDangerLevel = "Уровень опасности должен быть от 1 до 10";
    }

    private static bool HasErrors(ValidationAddVillain v) =>
        !string.IsNullOrEmpty(v.IncorrectName) ||
        !string.IsNullOrEmpty(v.IncorrectPart) ||
        !string.IsNullOrEmpty(v.IncorrectStand) ||
        !string.IsNullOrEmpty(v.IncorrectDescription) ||
        !string.IsNullOrEmpty(v.IncorrectUrlPhoto) ||
        !string.IsNullOrEmpty(v.IncorrectDangerLevel);
}