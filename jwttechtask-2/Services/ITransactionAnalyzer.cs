using JwtTechTask.Models;

namespace JwtTechTask.Services
{
    public interface ITransactionAnalyzer
    {
        TransactionAnalysisResult AnalyzeUser(UserTransactions user);
    }
}