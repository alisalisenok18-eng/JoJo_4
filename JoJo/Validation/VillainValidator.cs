using FluentValidation;
using JoJo.Models;

namespace JoJo.Validation;

public class VillainValidator : AbstractValidator<Villain>
{
    public VillainValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("Имя не может быть пустым")
            .MaximumLength(100).WithMessage("Имя не может быть длиннее 100 символов");

        RuleFor(x => x.Part)
            .NotEmpty().WithMessage("Часть не может быть пустой")
            .MaximumLength(100).WithMessage("Название части не может быть длиннее 100 символов");

        RuleFor(x => x.Stand)
            .NotEmpty().WithMessage("Поле «Стенд» не может быть пустым (укажите «—», если стенда нет)")
            .MaximumLength(100).WithMessage("Название стенда не может быть длиннее 100 символов");

        RuleFor(x => x.Description)
            .NotEmpty().WithMessage("Описание не может быть пустым")
            .MaximumLength(1000).WithMessage("Описание не может быть длиннее 1000 символов");

        RuleFor(x => x.UrlPhoto)
            .NotEmpty().WithMessage("Ссылка на фото не может быть пустой")
            .Must(BeAValidUrl).WithMessage("Ссылка на фото должна быть корректным URL");

        RuleFor(x => x.DangerLevel)
            .InclusiveBetween(1, 10).WithMessage("Уровень опасности должен быть от 1 до 10");
    }

    private static bool BeAValidUrl(string url) =>
        Uri.TryCreate(url, UriKind.Absolute, out _);
}