using CP2.Architecture;
using CP2.Architecture.Providers;
using CP2.Data.Global;
using System.Text.Json;
using System.Text.Json;

namespace CP2.Core;

public interface IRoomsBusiness
{
    Task<bool> SolutionIndexAsync(string code);
    Task<bool> SolutionRoom1Async(int num);
    Task<bool> SolutionRoom2Async(string code);
    Task<bool> SolutionRoom3Async(string code);
    Task<bool> SolutionRoom4Async(string code);
    Task<bool> SolutionRoom5Async();
    Task<bool> SolutionRoom6Async(int num);
    Task<bool> SolutionRoom7Async(string code);
    Task<bool> SolutionRoom8Async();
    Task<bool> SolutionRoom9Async(string code);
    Task<bool> SolutionRoom10Async(string code);
    Task<bool> SolutionRoom11Async(string code);
    Task<bool> SolutionRoom12Async(string code);
    Task<bool> SolutionRoom13Async(string code);
    Task<bool> SolutionRoom14Async(string code);
    Task<bool> CanExitTheRoomsAsync();
}

public class RoomsBusiness(
    IRestProvider restProvider,
    SecureHashService secureHashService,
    IReadOnlyDictionary<int, string> roomConfigs) : RoomsBase(restProvider, secureHashService, roomConfigs), IRoomsBusiness
{
    private readonly IRestProvider _restProvider = restProvider;

    public async Task<bool> SolutionTestAsync(string code)
    {
        // solucion aqui
        code = "test";

        // Respuesta es, valor de code = TANTO
        // codiguito aqui
        // lalalala lalalala
        // code = resultado de lalalal

        for (int i = 0; i < 10000; i++)
        {
            for (int j = 0; j < 2000; j++)
            {
                if (i == j)
                {
                    code = $"{i == j}";
                    break;
                }
            }
        }

        var resultHash = Evaluate(0, code);
        //var resultApi = await CallApiAsync("test", code);
        return (resultHash); // && resultApi);
    }


    public async Task<bool> SolutionIndexAsync(string code) //ROOM 0 
    {
        for (int a = 0; a < code.Length; a++)
            for (int b = 0; b < code.Length; b++)
                for (int c = 0; c < code.Length; c++)
                    for (int d = 0; d < code.Length; d++)
                        for (int e = 0; e < code.Length; e++)
                            for (int f = 0; f < code.Length; f++)
                                for (int g = 0; g < code.Length; g++)
                                {
                                    string temp = "";

                                    temp += code[a];
                                    temp += code[b];
                                    temp += code[c];
                                    temp += code[d];
                                    temp += code[e];
                                    temp += code[f];
                                    temp += code[g];

                                    if (Evaluate(0, temp))
                                    {
                                        return true;
                                    }
                                }

        return false;
    }

    public async Task<bool> SolutionRoom1Async(int code) //ROOM 1
    {
        for (int x = 2; x <= 10; x++)
        {
            string temp = $"{x}{x * x}{3 * x}{x * x * x}";

            if (Evaluate(1, temp))
            {
                return true;
            }
        }

        return false;
    }

    public async Task<bool> SolutionRoom2Async(string code) //ROOM 2 
    {
        string temp = code.Trim().ToUpper();

        return Evaluate(2, temp);
    }


    public async Task<bool> SolutionRoom3Async(string code)
    {
        // solucion aqui
        return true; // Placeholder logic
    }


    public async Task<bool> SolutionRoom4Async(string code) //Room 4 
    {
        await Task.CompletedTask;

        try
        {
            using var doc = JsonDocument.Parse(code ?? string.Empty);

            var words = doc.RootElement.GetProperty("foundWords").EnumerateArray()
                .Select(w => new
                {
                    Word = (w.GetProperty("word").GetString() ?? string.Empty)
                        .Trim().ToUpperInvariant().Replace("ENCAPSLAMIENTO", "ENCAPSULAMIENTO"),
                    StartCol = (w.GetProperty("start").GetProperty("column").GetString() ?? string.Empty).Trim().ToUpperInvariant(),
                    StartRow = w.GetProperty("start").GetProperty("row").GetInt32(),
                    EndCol = (w.GetProperty("end").GetProperty("column").GetString() ?? string.Empty).Trim().ToUpperInvariant(),
                    EndRow = w.GetProperty("end").GetProperty("row").GetInt32()
                })
                .OrderBy(w => w.Word, StringComparer.Ordinal)
                .Select(w => $"{w.Word} {w.StartRow} {w.StartCol} {w.EndRow} {w.EndCol}");

            var result = string.Join(",", words);

            return Evaluate(4, result);
        }
        catch (Exception ex) when (ex is JsonException or KeyNotFoundException or InvalidOperationException or FormatException)
        {
            return false;
        }
    }


    public async Task<bool> SolutionRoom5Async() //ROOM 5
    {
        // solucion aqui
        return true; // Placeholder logic
    }

    public async Task<bool> SolutionRoom6Async(int num)
    {
        // solucion aqui
        return true; // Placeholder logic
    }

    public async Task<bool> SolutionRoom7Async(string code)
    {
        // solucion aqui
        return true; // Placeholder logic
    }

    public async Task<bool> SolutionRoom8Async()
    {
        // solucion aqui
        return true; // Placeholder logic
    }

    public async Task<bool> SolutionRoom9Async(string code)
    {
        // solucion aqui
        return true; // Placeholder logic
    }

    public async Task<bool> SolutionRoom10Async(string code)
    {
        // solucion aqui
        return true; // Placeholder logic
    }

    public async Task<bool> SolutionRoom11Async(string code)
    {
        // solucion aqui
        return true; // Placeholder logic
    }

    public async Task<bool> SolutionRoom12Async(string code)
    {
        // solucion aqui
        return true; // Placeholder logic
    }

    public async Task<bool> SolutionRoom13Async(string code)
    {
        // solucion aqui
        return true; // Placeholder logic
    }

    public async Task<bool> SolutionRoom14Async(string code)
    {
        // solucion aqui
        return true; // Placeholder logic
    }

    public async Task<bool> CanExitTheRoomsAsync()
    {
        // Same 15-puzzle payload as Views/Rooms/Room15.cshtml (id + Caesar glyph + binary).
        var tiles = new (int Id, char Sig, string Enc)[]
        {
            (15, 'Z', "01011010"),
            (3,  'L', "01001100"),
            (8,  'R', "01010010"),
            (1,  'H', "01001000"),
            (12, 'S', "01010011"),
            (6,  'R', "01010010"),
            (10, 'Q', "01010001"),
            (4,  'W', "01010111"),
            (14, 'R', "01010010"),
            (7,  'H', "01001000"),
            (11, 'Q', "01010001"),
            (2,  '[', "01011011"),
            (13, 'R', "01010010"),
            (9,  'U', "01010101"),
            (5,  'G', "01000111")
        };

        const int secretApiShift = 3;

        var code = new string(
            tiles
                .OrderBy(tile => tile.Id)
                .Take(4)
                .Select(tile => (char)Convert.ToInt32(tile.Enc, 2))
                .Select(glyph => (char)(glyph - secretApiShift))
                .ToArray()
        ).ToLowerInvariant();

        var resultHash = Evaluate(15, code);
        await Task.CompletedTask;
        return resultHash;
    }
}
