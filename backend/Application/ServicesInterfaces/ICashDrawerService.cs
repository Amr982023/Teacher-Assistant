using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Application.DTOs;
using Domain.Common;
using Domain.Models;

namespace Application.ServicesInterfaces
{
    public interface ICashDrawerService
    {
        Task<Result<CashDrawerSummaryDto>> GetSummaryAsync(DateTime? from, DateTime? to);
        Task<Result<PagedResult<CashTransactionDto>>> GetLedgerAsync(DateTime? from, DateTime? to, int page, int pageSize);

        // Called by PaymentService / DeductionService right after a successful create.
        Task<Result<CashTransaction>> RecordPaymentAsync(int paymentId, decimal amount, string? note = null);
        Task<Result<CashTransaction>> RecordDeductionAsync(int deductionId, decimal amount, string? note = null);

        // Adds a compensating "In" or "Out" entry — used when a payment/deduction is deleted,
        // so the running balance stays accurate without ever mutating a past ledger line.
        Task<Result<CashTransaction>> RecordReversalAsync(CashTransactionSource source, int referenceId, decimal amount, string note);

        Task<Result<CashTransaction>> AddManualAsync(CashDirection direction, decimal amount, string note);
    }
}
