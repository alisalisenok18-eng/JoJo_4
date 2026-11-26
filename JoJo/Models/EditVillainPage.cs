using JoJo.Validation;

namespace JoJo.Models;

public class EditVillainPage
{
    public Villain Villain { get; set; }
    public ValidationEditVillain ValidationEditVillain { get; set; }
}