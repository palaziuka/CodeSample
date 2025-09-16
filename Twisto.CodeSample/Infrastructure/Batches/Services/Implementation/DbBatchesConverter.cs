using System.Globalization;
using Twisto.CodeSample.Infrastructure.Batches.DbContext.Models;
using Twisto.CodeSample.Infrastructure.TwistoApi.Models.Batch;

namespace Twisto.CodeSample.Infrastructure.Batches.Services.Implementation;

internal class DbBatchesConverter : IDbBatchesConverter
{
    public DbBatch Convert(BatchesResponse.Batch batch)
    {

        var dbBatch = new DbBatch()
        {
            Id = batch.Id,
            State =batch.State,
            SettlementDate = DateOnly.Parse(batch.SettlementDate, CultureInfo.InvariantCulture),
            Amount = decimal.Parse(batch.Amount, CultureInfo.InvariantCulture), 
            OrderAmount= decimal.Parse(batch.OrderAmount, CultureInfo.InvariantCulture),
            MarginAmount = decimal.Parse(batch.MarginAmount, CultureInfo.InvariantCulture),
            RefundAmount = decimal.Parse(batch.RefundAmount, CultureInfo.InvariantCulture),
            DeductMargin = batch.DeductMargin
        };

        return dbBatch;
    }
}