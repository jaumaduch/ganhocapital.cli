using GanhoCapital.Application.DTOs;
using GanhoCapital.Domain.Entities;
using GanhoCapital.Domain.Interfaces;

namespace GanhoCapital.Application.UseCases
{
    public sealed class ProcessOperationsUseCase
    {
        private readonly IGanhoCapitalService _svc;

        public ProcessOperationsUseCase(IGanhoCapitalService svc) => _svc = svc;

        public IReadOnlyList<TaxResultDto> Execute(IReadOnlyList<OperationDto> operations)
        {
            var portfolio = new Portfolio();
            var result = new List<TaxResultDto>(operations.Count);

            foreach (var op in operations)
            {
                if (op.Operation == "buy")
                {
                    _svc.Buy(portfolio, op.UnitCost, op.Quantity);
                    result.Add(new TaxResultDto { Tax = 0m });
                }
                else
                {
                    var tax = _svc.Sell(portfolio, op.UnitCost, op.Quantity);
                    result.Add(new TaxResultDto { Tax = tax });
                }
            }
            return result;
        }
    }
}
