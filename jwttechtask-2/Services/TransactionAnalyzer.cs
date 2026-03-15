using JwtTechTask.Models;

namespace JwtTechTask.Services
{
    public class TransactionAnalyzer : ITransactionAnalyzer
    {
        public TransactionAnalysisResult AnalyzeUser(UserTransactions user)
        {
            var totalsByCurrency = new Dictionary<string, decimal>();

            foreach (var tx in user.Transactions)
            {
                if (!tx.Meta.Confirmed)
                {
                    continue;
                }

                if (!totalsByCurrency.ContainsKey(tx.Currency))
                {
                    totalsByCurrency[tx.Currency] = 0m;
                }

                totalsByCurrency[tx.Currency] += tx.Amount;
            }

            return new TransactionAnalysisResult(
                totalTransactions: user.Transactions.Count,
                confirmedTotalsByCurrency: totalsByCurrency
            );
        }
    }
}