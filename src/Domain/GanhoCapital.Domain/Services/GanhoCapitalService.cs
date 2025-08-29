using GanhoCapital.Domain.Entities;
using GanhoCapital.Domain.Interfaces;

namespace GanhoCapital.Domain.Services
{
    public sealed class GanhoCapitalService : IGanhoCapitalService
    {
        private static decimal Round2(decimal v) => Math.Round(v, 2, MidpointRounding.AwayFromZero);

        public void Buy(Portfolio portfolio, decimal unitPrice, long quantity)
        {
            if (portfolio is null) 
                throw new ArgumentNullException(nameof(portfolio));
            if (quantity <= 0) 
                throw new ArgumentOutOfRangeException(nameof(quantity));
            if (unitPrice < 0) 
                throw new ArgumentOutOfRangeException(nameof(unitPrice));

            var totalCostExisting = portfolio.AveragePrice * portfolio.TotalQuantity;
            var totalCostNew = unitPrice * quantity;
            var newQty = portfolio.TotalQuantity + quantity;

            portfolio.AveragePrice = newQty == 0 ? 0m : (totalCostExisting + totalCostNew) / newQty;
            portfolio.TotalQuantity = newQty;
        }

        public decimal Sell(Portfolio portfolio, decimal unitPrice, long quantity)
        {
            if (portfolio is null) 
                throw new ArgumentNullException(nameof(portfolio));
            if (quantity <= 0) 
                throw new ArgumentOutOfRangeException(nameof(quantity));
            if (unitPrice < 0) 
                throw new ArgumentOutOfRangeException(nameof(unitPrice));
            if (quantity > portfolio.TotalQuantity) 
                throw new InvalidOperationException("Venda acima da posição disponível.");

            var totalOperation = unitPrice * quantity;
            var rawProfit = (unitPrice - portfolio.AveragePrice) * quantity;

            decimal tax;

            if (rawProfit <= 0m)
            {
                portfolio.AccumulatedLoss += Math.Abs(rawProfit);
                tax = 0m;
            }
            else
            {
                if (totalOperation <= 20000m)
                {
                    tax = 0m;
                }
                else
                {
                    var lossToConsume = Math.Min(portfolio.AccumulatedLoss, rawProfit);
                    var taxableProfit = rawProfit - lossToConsume;

                    portfolio.AccumulatedLoss -= lossToConsume;
                    tax = Round2(taxableProfit * 0.20m);
                }
            }

            portfolio.TotalQuantity -= quantity;

            return tax;
        }
    }
}
