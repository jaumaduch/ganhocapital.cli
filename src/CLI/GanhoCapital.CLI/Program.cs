using System.Text.Json;
using GanhoCapital.Application.DTOs;
using GanhoCapital.Application.UseCases;
using GanhoCapital.CLI.IO;
using GanhoCapital.Domain.Services;

var jsonOptions = new JsonSerializerOptions
{
    WriteIndented = false,
    AllowTrailingCommas = true,
    ReadCommentHandling = JsonCommentHandling.Skip
};

var useCase = new ProcessOperationsUseCase(new GanhoCapitalService());

TextReader reader = (args.Length > 0 && File.Exists(args[0]))
    ? new StreamReader(args[0])
    : Console.In;

foreach (var json in JsonInput.ReadJsonBlocks(reader))
{
    var ops = JsonSerializer.Deserialize<List<OperationDto>>(json, jsonOptions) ?? [];
    var res = useCase.Execute(ops);
    Console.WriteLine(JsonSerializer.Serialize(res, jsonOptions));
}
