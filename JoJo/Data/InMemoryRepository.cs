using JoJo.Models;

namespace JoJo.Data;

public class InMemoryRepository : IRepository
{
    private readonly List<Character> characters;
    private readonly List<Villain> villains;
    private readonly HashSet<int> favoriteIds = new();

    private int nextCharacterId;
    private int nextVillainId;

    public InMemoryRepository()
    {
        characters = new List<Character>
        {
            new Character
            {
                Id = 1, Name = "Джонатан Джостар",
                Part = "Phantom Blood (Часть 1)", Stand = "—",
                Description = "Первый ДжоДжо. Благородный и добрый джентльмен, мастер боевых искусств.",
                UrlPhoto = "https://i.pinimg.com/736x/cf/7a/80/cf7a809bcb5cce074f0ed6d6488ed08a.jpg"
            },
            new Character
            {
                Id = 2, Name = "Джозеф Джостар",
                Part = "Battle Tendency (Часть 2)", Stand = "Hermit Purple",
                Description = "Внук Джонатана. Хитрый и находчивый, использует Хамона в бою.",
                UrlPhoto = "https://i.pinimg.com/736x/3c/4f/e7/3c4fe7e5bb4d93091f64afc8d1c8135e.jpg"
            },
            new Character
            {
                Id = 3, Name = "Дзётаро Кудзё",
                Part = "Stardust Crusaders (Часть 3)", Stand = "Star Platinum",
                Description = "Самый известный ДжоДжо. Спокойный и решительный, владеет мощным Стендом.",
                UrlPhoto = "https://i.pinimg.com/originals/a9/9c/6a/a99c6aca8644814e5eb827e93c69f39c.jpg"
            },
            new Character
            {
                Id = 4, Name = "Джоскэ Хигашиката",
                Part = "Diamond is Unbreakable (Часть 4)", Stand = "Crazy Diamond",
                Description = "Внебрачный сын Джозефа. Добродушный парень, способный восстанавливать предметы.",
                UrlPhoto = "https://cdn.kanobu.ru/articles/pics/2207d913-c72e-42e3-9106-7f237ca6e5bc.jpg"
            },
            new Character
            {
                Id = 5, Name = "Джорно Джованна",
                Part = "Golden Wind (Часть 5)", Stand = "Gold Experience",
                Description = "Сын DIO. Мечтает стать «Ганг-звездой» и борется с мафией.",
                UrlPhoto = "https://i.pinimg.com/736x/e6/1c/61/e61c61bfe1abeaa387a996079ce0d763.jpg"
            },
            new Character
            {
                Id = 6, Name = "Джолин Кудзё",
                Part = "Stone Ocean (Часть 6)", Stand = "Stone Free",
                Description = "Дочь Дзётаро. Отважная девушка, сражающаяся за свободу в тюрьме.",
                UrlPhoto = "https://i.pinimg.com/originals/81/ec/f1/81ecf1d461bb6c66dbf79e6ac1009379.png"
            },
            new Character
            {
                Id = 7, Name = "Джонни Джостар",
                Part = "Steel Ball Run (Часть 7)", Stand = "Tusk",
                Description = "Парализованный жокей, участник гонки «Steel Ball Run», ищущий исцеление.",
                UrlPhoto = "https://i.pinimg.com/736x/66/ad/e2/66ade2df93db3e8ea883e7300b998d8b.jpg"
            },
            new Character
            {
                Id = 8, Name = "Джодио Джостар",
                Part = "JoJolion (Часть 8)", Stand = "Soft & Wet",
                Description = "Загадочный юноша с амнезией, обладающий силой пузырей.",
                UrlPhoto = "https://i.pinimg.com/736x/75/6a/39/756a39aef225e029d4c78ee1d7752175.jpg"
            }
        };

        villains = new List<Villain>
        {
            new Villain
            {
                Id = 1, Name = "DIO", Part = "Phantom Blood / Stardust Crusaders",
                Stand = "The World",
                Description = "Главный антагонист первых трёх частей. Вампир, обладающий силой останавливать время.",
                UrlPhoto = "https://avatars.mds.yandex.net/i?id=df90db8a28cdde93bfa96f46efd11427_l-5235723-images-thumbs&n=13",
                DangerLevel = 10
            },
            new Villain
            {
                Id = 2, Name = "Кира Ёсикагэ", Part = "Diamond is Unbreakable",
                Stand = "Killer Queen",
                Description = "Маньяк-убийца из Морио. Способен превращать всё, к чему прикоснётся, в бомбу.",
                UrlPhoto = "https://avatars.mds.yandex.net/i?id=de3c3fbe2973eea7515d97c388a0b03269c98a78-4871215-images-thumbs&n=13",
                DangerLevel = 9
            },
            new Villain
            {
                Id = 3, Name = "Диавolo", Part = "Golden Wind",
                Stand = "King Crimson",
                Description = "Босс мафии Passione. Управляет временем и стирает его фрагменты.",
                UrlPhoto = "https://avatars.mds.yandex.net/i?id=046b21708553e799a265355b17e0daeb2d46f518-4557590-images-thumbs&n=13",
                DangerLevel = 9
            }
        };

        nextCharacterId = characters.Max(c => c.Id) + 1;
        nextVillainId = villains.Max(v => v.Id) + 1;
    }


    public Task<List<Character>> GetAllCharactersAsync(int countSkip, int countTake) =>
        Task.FromResult(characters.Skip(countSkip).Take(countTake).ToList());

    public Character? GetCharacterById(int id) => characters.FirstOrDefault(c => c.Id == id);

    public void UpdateCharacter(Character character)
    {
        var existing = characters.FirstOrDefault(c => c.Id == character.Id);
        if (existing == null) return;

        existing.Name = character.Name;
        existing.Part = character.Part;
        existing.Stand = character.Stand;
        existing.Description = character.Description;
        existing.UrlPhoto = character.UrlPhoto;
    }

    public void UpdateVillain(Villain villain)
    {
        var existing = villains.FirstOrDefault(v => v.Id == villain.Id);
        if (existing == null) return;

        existing.Name = villain.Name;
        existing.Part = villain.Part;
        existing.Stand = villain.Stand;
        existing.Description = villain.Description;
        existing.UrlPhoto = villain.UrlPhoto;
        existing.DangerLevel = villain.DangerLevel;
    }

    public List<Character>? FilterCharacters(string searchString, int countSkip, int countTake) =>
        characters
            .Where(c => c.Name.ToLower().Contains(searchString.ToLower()))
            .Skip(countSkip).Take(countTake).ToList();

    public Task<int> GetCharactersCountAsync(string? searchString)
    {
        var count = string.IsNullOrEmpty(searchString)
            ? characters.Count
            : characters.Count(c => c.Name.ToLower().Contains(searchString.ToLower()));
        return Task.FromResult(count);
    }

    public void AddCharacter(Character character)
    {
        character.Id = nextCharacterId++;
        characters.Add(character);
    }


    public Task<List<Villain>> GetAllVillainsAsync(int countSkip, int countTake) =>
        Task.FromResult(villains.Skip(countSkip).Take(countTake).ToList());

    public Villain? GetVillainById(int id) => villains.FirstOrDefault(v => v.Id == id);

    public List<Villain>? FilterVillains(string searchString, int countSkip, int countTake) =>
        villains
            .Where(v => v.Name.ToLower().Contains(searchString.ToLower()))
            .Skip(countSkip).Take(countTake).ToList();

    public Task<int> GetVillainsCountAsync(string? searchString)
    {
        var count = string.IsNullOrEmpty(searchString)
            ? villains.Count
            : villains.Count(v => v.Name.ToLower().Contains(searchString.ToLower()));
        return Task.FromResult(count);
    }

    public void AddVillain(Villain villain)
    {
        villain.Id = nextVillainId++;
        villains.Add(villain);
    }

    public bool IsFavorite(int id) => favoriteIds.Contains(id);
    public void AddFavorite(int id)
    {
        if (GetCharacterById(id) != null) favoriteIds.Add(id);
    }
    public void RemoveFavorite(int id) => favoriteIds.Remove(id);
    public List<Character> GetFavorites() => characters.Where(c => favoriteIds.Contains(c.Id)).ToList();
    public int GetFavoritesCount() => favoriteIds.Count;
}