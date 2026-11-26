using JoJo.Models;

namespace JoJo.Data;

public interface IRepository
{
    void UpdateCharacter(Character character);
    void UpdateVillain(Villain villain);

    Task<List<Character>> GetAllCharactersAsync(int countSkip, int countTake);
    Character? GetCharacterById(int id);
    List<Character>? FilterCharacters(string searchString, int countSkip, int countTake);
    Task<int> GetCharactersCountAsync(string? searchString);
    void AddCharacter(Character character);

    Task<List<Villain>> GetAllVillainsAsync(int countSkip, int countTake);
    Villain? GetVillainById(int id);
    List<Villain>? FilterVillains(string searchString, int countSkip, int countTake);
    Task<int> GetVillainsCountAsync(string? searchString);
    void AddVillain(Villain villain);

    bool IsFavorite(int id);
    void AddFavorite(int id);
    void RemoveFavorite(int id);
    List<Character> GetFavorites();
    int GetFavoritesCount();
}