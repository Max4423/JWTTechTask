namespace JwtTechTask.Services
{
    public class TransactionAnalysisResult
    {
        public int TotalTransactions { get; }
        public IReadOnlyDictionary<string, decimal> ConfirmedTotalsByCurrency { get; }

        public TransactionAnalysisResult(int totalTransactions, IReadOnlyDictionary<string, decimal> confirmedTotalsByCurrency)
        {
            TotalTransactions = totalTransactions;
            ConfirmedTotalsByCurrency = confirmedTotalsByCurrency;
        }
    }
}