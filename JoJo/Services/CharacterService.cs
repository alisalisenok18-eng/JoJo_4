using JoJo.Data;
using JoJo.Models;

namespace JoJo.Services;

public class CharacterService(IRepository _repository)
{
    private const int MinPage = 1;
    private const int CountElementsOnPage = 8;

    public async Task<ResponceIndexModel<Character>> GetCharactersAsync(RequestIndexModel indexModel)
    {
        FormatInputRequest(indexModel);

        var allCount = await _repository.GetCharactersCountAsync(indexModel.SearchString);

        var responce = new ResponceIndexModel<Character>(
            indexModel.SearchString,
            indexModel.Page,
            allCount,
            CountElementsOnPage);

        ValidatePageNumber(indexModel, responce);

        var countSkip = 0;
        var countTake = CountElementsOnPage * indexModel.Page;

        List<Character>? characters;
        if (!string.IsNullOrEmpty(indexModel.SearchString))
            characters = _repository.FilterCharacters(indexModel.SearchString, countSkip, countTake);
        else
            characters = await _repository.GetAllCharactersAsync(countSkip, countTake);

        responce.Items = characters;
        return responce;
    }

    private void FormatInputRequest(RequestIndexModel indexModel)
    {
        if (indexModel?.SearchString != null)
            indexModel.SearchString = indexModel.SearchString.Trim();
    }

    private static void ValidatePageNumber(RequestIndexModel indexModel, ResponceIndexModel<Character> responce)
    {
        if (indexModel.Page > responce.TotalPages || indexModel.Page < MinPage)
            throw new ArgumentOutOfRangeException("Вышли за диапазон страницы");
    }
}