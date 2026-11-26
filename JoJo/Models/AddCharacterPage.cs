using JoJo.Validation;

namespace JoJo.Models;

public class AddCharacterPage
{
    public ValidationAddCharacter ValidationAddCharacter { get; set; }
    public Character Character { get; set; }
}