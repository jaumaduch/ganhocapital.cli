using FluentAssertions;
using GanhoCapital.Application.DTOs;
using GanhoCapital.Application.UseCases;
using GanhoCapital.Domain.Services;

namespace CapitalGains.Application.Tests;

public class ProcessOperationsUseCaseTests
{
    private static ProcessOperationsUseCase CreateUseCase()
        => new(new GanhoCapitalService());

    [Fact]
    public void Caso3_DoEnunciado_DeveRetornar_0_0_1000()
    {
        var useCase = CreateUseCase();

        var ops = new List<OperationDto>
        {
            new() { Operation="buy",  UnitCost=10m, Quantity=10000 },
            new() { Operation="sell", UnitCost=5m,  Quantity=5000  },
            new() { Operation="sell", UnitCost=20m, Quantity=3000  },
        };

        var res = useCase.Execute(ops).Select(x => x.Tax).ToArray();

        res.Should().Equal(0m, 0m, 1000m);
    }

    [Fact]
    public void Caso6_ParteFinal_DeveGerarImposto_3000()
    {
        var useCase = CreateUseCase();

        var ops = new List<OperationDto>
        {
            new() { Operation="buy",  UnitCost=10m, Quantity=10000 },
            new() { Operation="sell", UnitCost=2m,  Quantity=5000  },
            new() { Operation="sell", UnitCost=20m, Quantity=2000  },
            new() { Operation="sell", UnitCost=20m, Quantity=2000  },
            new() { Operation="sell", UnitCost=25m, Quantity=1000  },
        };

        var res = useCase.Execute(ops).Select(x => x.Tax).ToArray();

        res.Should().Equal(0m, 0m, 0m, 0m, 3000m);
    }

    [Fact]
    public void Isencao_Ate20000_NaoAlteraPrejuizo()
    {
        var useCase = CreateUseCase();

        var ops = new List<OperationDto>
        {
            new() { Operation="buy",  UnitCost=10m, Quantity=10000 },
            new() { Operation="sell", UnitCost=5m,  Quantity=5000  },
            new() { Operation="sell", UnitCost=20m, Quantity=1000  },
            new() { Operation="sell", UnitCost=30m, Quantity=2000  },
        };

        var res = useCase.Execute(ops).Select(x => x.Tax).ToArray();

        res.Should().Equal(0m, 0m, 0m, 3000m);
    }
}
