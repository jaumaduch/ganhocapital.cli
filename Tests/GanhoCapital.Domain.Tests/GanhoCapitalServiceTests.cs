using FluentAssertions;
using GanhoCapital.Domain.Entities;
using GanhoCapital.Domain.Services;

namespace CapitalGains.Domain.Tests;

public class GanhoCapitalServiceTests
{
    private readonly GanhoCapitalService _svc = new();
    private Portfolio NewP() => new();

    [Fact]
    public void Buy_DeveAtualizarMediaPonderadaEQuantidade()
    {
        var p = NewP();

        _svc.Buy(p, 10m, 100);
        _svc.Buy(p, 25m, 50);

        p.TotalQuantity.Should().Be(150);
        p.AveragePrice.Should().Be((10m * 100 + 25m * 50) / 150m);
    }

    [Fact]
    public void Sell_Prejuizo_DeveAcumularLossESemImposto()
    {
        var p = NewP();
        _svc.Buy(p, 10m, 1000);

        var tax = _svc.Sell(p, 5m, 400);

        tax.Should().Be(0m);
        p.AccumulatedLoss.Should().Be(2000m);
    }

    [Fact]
    public void Sell_LucroComIsencao_OperacaoTotalAte20000_NaoConsomeLossENaoPagaImposto()
    {
        var p = NewP();
        _svc.Buy(p, 10m, 10000);
        _svc.Sell(p, 5m, 5000);

        var tax = _svc.Sell(p, 20m, 1000);

        tax.Should().Be(0m);
        p.AccumulatedLoss.Should().Be(25000m);
    }

    [Fact]
    public void Sell_LucroTributavel_DeveConsumirLossEApenasTributarExcedente()
    {
        var p = NewP();
        _svc.Buy(p, 10m, 10000);
        _svc.Sell(p, 5m, 5000);

        var tax = _svc.Sell(p, 20m, 3000);

        tax.Should().Be(1000m);
        p.AccumulatedLoss.Should().Be(0m);
    }

    [Fact]
    public void Sell_SemLucroNemPrejuizo_TaxZero()
    {
        var p = NewP();
        _svc.Buy(p, 10m, 10000);
        _svc.Buy(p, 25m, 5000);
        var tax = _svc.Sell(p, 15m, 10000);

        tax.Should().Be(0m);
        p.AccumulatedLoss.Should().Be(0m);
    }
}
