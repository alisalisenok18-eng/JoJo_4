using JoJo.Data;
using JoJo.Models;

namespace JoJo.Services;

public class VillainService(IRepository _repository)
{
    private const int MinPage = 1;
    private const int CountElementsOnPage = 8;

    public async Task<ResponceIndexModel<Villain>> GetVillainsAsync(RequestIndexModel indexModel)
    {
        if (indexModel?.SearchString != null)
            indexModel.SearchString = indexModel.SearchString.Trim();

        var allCount = await _repository.GetVillainsCountAsync(indexModel?.SearchString);

        var responce = new ResponceIndexModel<Villain>(
            indexModel?.SearchString,
            indexModel?.Page ?? 1,
            allCount,
            CountElementsOnPage);

        if ((indexModel?.Page ?? 1) > responce.TotalPages || (indexModel?.Page ?? 1) < MinPage)
            throw new ArgumentOutOfRangeException("Вышли за диапазон страницы");

        var countSkip = 0;
        var countTake = CountElementsOnPage * (indexModel?.Page ?? 1);

        List<Villain>? villains;
        if (!string.IsNullOrEmpty(indexModel?.SearchString))
            villains = _repository.FilterVillains(indexModel.SearchString, countSkip, countTake);
        else
            villains = await _repository.GetAllVillainsAsync(countSkip, countTake);

        responce.Items = villains;
        return responce;
    }
}