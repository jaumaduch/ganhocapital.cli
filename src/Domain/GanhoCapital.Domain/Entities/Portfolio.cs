
namespace GanhoCapital.Domain.Entities
{
    public sealed class Portfolio
    {
        public decimal AveragePrice { get; internal set; } = 0m;
        public long TotalQuantity { get; internal set; } = 0;
        public decimal AccumulatedLoss { get; internal set; } = 0m;

        public void Reset()
        {
            AveragePrice = 0m;
            TotalQuantity = 0;
            AccumulatedLoss = 0m;
        }
    }
}
