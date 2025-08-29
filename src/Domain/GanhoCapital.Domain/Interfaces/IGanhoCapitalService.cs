using GanhoCapital.Domain.Entities;

namespace GanhoCapital.Domain.Interfaces
{
    public interface IGanhoCapitalService
    {
        void Buy(Portfolio portfolio, decimal unitPrice, long quantity);
        decimal Sell(Portfolio portfolio, decimal unitPrice, long quantity);
    }
}
