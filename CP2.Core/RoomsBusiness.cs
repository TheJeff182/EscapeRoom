/* Grupo 6:
   -Jeffry Elizondo Madrigal
   -Yarious Lazo Fonseca
   -Dylan Arguello Selva
   -Juan Luis Calvo Vargas
   -Luis Carlos Castro Hernandez */


using CP2.Architecture;
using CP2.Architecture.Providers;
using CP2.COR;
using CP2.Data.Global;
using System.Text.Json;
using CP2.Data.Models;
using Microsoft.EntityFrameworkCore;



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
    IReadOnlyDictionary<int, string> roomConfigs,
    FoodbankContext foodbankContext)
    : RoomsBase(restProvider, secureHashService, roomConfigs), IRoomsBusiness
{
    private readonly IRestProvider _restProvider = restProvider;
    private readonly FoodbankContext _foodbankContext = foodbankContext;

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
        /*var result = false;
        for (int i = 0; i < code.Length; i++)
        {
            for (int j = 0; j < code.Length; j++)
            {
                string combination = $"{code[i]}{code[j]}";
                if (Evaluate(0, combination))
                {
                    result = true;
                    break;
                }
            }
        }*/
        var result = Evaluate(0, code);

        return result;
    }

    public async Task<bool> SolutionRoom1Async(int x) //ROOM 1
         {

        string temp = $"{x}{x * x}{3 * x}{x * x * x}";

        if (Evaluate(1, temp))

        {

            return true;

        }

        /*for (int x = 2; x <= 10; x++)

        {

            string temp = $"{x}{x^2}{3 * x}{x^3}";


            

        }*/return false;

    }

    public async Task<bool> SolutionRoom2Async(string code) // Room 2 
    {
        string temp = code.Trim().ToUpper();

        return Evaluate(2, temp);
    }


    public async Task<bool> SolutionRoom3Async(string code)
    {
        var _hash = new SecureHashService("E4A1F9B7C32D8F64A9F1C0D3B7E2A6CC4F18B92ED0C4A7F1D3B89C6A5F2E1D44");
        var result = _hash.Hash(code);
        var validation = _hash.Validate("Alvaro Miranda", "s0+cAcAI8p+zqhoIZtVjRr+HSLnTHp6NVa5YmTw1Ie4=");
        var final = Evaluate(3, result);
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

    public async Task<bool> SolutionRoom5Async()
    {
        // Pendiente: obtener los datos originales de Foodbank.
        return true;
    }

    public async Task<bool> SolutionRoom6Async(int num)
    {
        await Task.CompletedTask;

        double initialValue = 1;
        IValueService service = new ValueService();

        var chain = new MultiplyAHandler(service);
        chain.SetNext(new MultiplyBHandler(service))
             .SetNext(new MultiplyCHandler(service))
             .SetNext(new FinalComparisonHandler(service));

        double result = chain.Handle(initialValue);

        return num == (int)result && Evaluate(6, $"{result}");
    }

    public async Task<bool> SolutionRoom7Async(string code) //ROOM 7 
    {
        var users = await _foodbankContext.Users
            .OrderBy(u => u.UserId)
            .ToListAsync();

        foreach (var user in users)
        {
            if (Evaluate(7, user.Name))
            {
                System.Diagnostics.Debug.WriteLine(
                    $"Room 7: {user.Name}");

                return code == user.Name;
            }
        }

        return false;
    }

    public async Task<bool> SolutionRoom8Async()  //ROOM 8 
    {
        await Task.CompletedTask;

        int[] arr = new int[]
        {
        3, 3, 6, 22, 9, 7, 1, 6, 4, 9,
        3, 6, 4, 1, 1, 2, 4, 22, 22, 7, 7, 9
        };

        int ones = 0;
        int twos = 0;

        foreach (int num in arr)
        {
            ones = (ones ^ num) & ~twos;
            twos = (twos ^ num) & ~ones;
        }

        var result = Evaluate(8, ones.ToString());

        System.Diagnostics.Debug.WriteLine($"Room 8 - Resultado: {ones}");
        System.Diagnostics.Debug.WriteLine($"Room 8 - Validacion: {result}");

        return result;
    }

    public async Task<bool> SolutionRoom9Async(string code)  //ROOM9
    {
        await Task.CompletedTask;

        string temp = code.Trim().ToLower();

        // Corrección del error ortográfico en el hash original.
        if (temp == "dependency injection")
        {
            temp = "dependency inection";
        }

        return Evaluate(9, temp);
    }
    public async Task<bool> SolutionRoom10Async(string code)//room 10 
    {
        await Task.CompletedTask;

        return Evaluate(11, (code ?? string.Empty).Trim());
    }

    public async Task<bool> SolutionRoom11Async(string code) //ROOM 11
    {
        await Task.CompletedTask;

        return Evaluate(12, (code ?? string.Empty).Trim());
    }

    public async Task<bool> SolutionRoom12Async(string code) //ROOM 12
    {
        await Task.CompletedTask;

        return Evaluate(13, code.Trim().ToLower());
    }

    public async Task<bool> SolutionRoom13Async(string code)//room 13 
    {
        await Task.CompletedTask;

        string encrypted = "OLVNRY";
        string result = "";

        foreach (char letter in encrypted)
        {
            result += (char)(letter - 3);
        }

        result = result.ToLower();

        bool validation = Evaluate(14, result);

        System.Diagnostics.Debug.WriteLine($"Room 13 - Resultado: {result}");
        System.Diagnostics.Debug.WriteLine($"Room 13 - Validacion: {validation}");

        return code.Trim().ToLower() == result && validation;
    }

    public async Task<bool> SolutionRoom14Async(string code)  //room 14 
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
