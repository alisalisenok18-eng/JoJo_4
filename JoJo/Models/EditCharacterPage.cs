using JoJo.Validation;

namespace JoJo.Models;

public class EditCharacterPage
{
    public Character Character { get; set; }
    public ValidationEditCharacter ValidationEditCharacter { get; set; }
}