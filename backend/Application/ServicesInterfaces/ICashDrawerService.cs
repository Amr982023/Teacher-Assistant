using System;
using System.Threading.Tasks;
using Application.DTOs;
using Domain.Common;
using Domain.Models;

namespace Application.ServicesInterfaces
{
    public interface ICashDrawerService
    {
        Task<Result<DrawerSessionDto>> GetCurrentSessionAsync();
        Task<Result<DrawerSessionDto>> OpenSessionAsync(int userId, string? notes);
        Task<Result<DrawerSessionDto>> CloseSessionAsync(int userId, int sessionId, decimal countedCash, string? notes);
        Task<Result<DrawerSessionDto>> GetSessionAsync(int sessionId);
        Task<Result<PagedResult<DrawerSessionDto>>> GetSessionsAsync(int page, int pageSize);

        Task<Result<CashDrawerSummaryDto>> GetSummaryAsync(DateOnly? from, DateOnly? to);
        Task<Result<PagedResult<CashTransactionDto>>> GetLedgerAsync(
            DateOnly? from, DateOnly? to, int? methodId, int? sessionId, int page, int pageSize);

        Task<Result<CashTransaction>> RecordPaymentAsync(
            int paymentId, decimal amount, int? paymentMethodId, int? userId,
            string? note = null, CashTransactionKind kind = CashTransactionKind.Collection);

        Task<Result<CashTransaction>> RecordPaymentInOpenTransactionAsync(
            int paymentId, decimal amount, int? paymentMethodId, int? userId, string? note = null,
            CashTransactionKind kind = CashTransactionKind.Collection);

        Task<Result<CashTransaction>> RecordDeductionAsync(
            int deductionId, decimal amount, int? paymentMethodId, int? userId, string? note = null);

        Task<Result<CashTransaction>> RecordReversalAsync(
            CashTransactionSource source, int referenceId, decimal amount, int? userId, string note);

        Task<Result<CashTransaction>> AddManualAsync(
            CashDirection direction, decimal amount, string note, int? paymentMethodId, int userId);
    }
}
