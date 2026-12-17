using System;
using System.Collections.Generic;
using System.Linq;
using Domain.Models;

namespace Application.Common
{
    public static class CashDrawerMath
    {
        public static decimal Signed(CashDirection direction, decimal amount)
            => direction == CashDirection.In ? amount : -amount;

        public static decimal Round(decimal value) => Math.Round(value, 2, MidpointRounding.AwayFromZero);

        public static decimal Net(IEnumerable<CashMovementLine> movements)
            => movements.Sum(m => Signed(m.Direction, m.Amount));

        public static decimal NetCash(IEnumerable<CashMovementLine> movements)
            => movements.Where(m => m.IsCash).Sum(m => Signed(m.Direction, m.Amount));

        public static decimal ExpectedClosing(decimal opening, IEnumerable<CashMovementLine> movements)
            => Round(opening + Net(movements));

        public static decimal ExpectedCashClosing(decimal openingCash, IEnumerable<CashMovementLine> movements)
            => Round(openingCash + NetCash(movements));

        public static decimal Variance(decimal countedCash, decimal expectedCashClosing)
            => Round(countedCash - expectedCashClosing);

        public static IReadOnlyList<CashMethodSplit> SplitByMethod(IEnumerable<CashMovementLine> movements)
            => movements
                .GroupBy(m => (m.MethodId, m.MethodName))
                .Select(g =>
                {
                    var collected = g.Where(m => m.Direction == CashDirection.In).Sum(m => m.Amount);
                    var refunded = g.Where(m => m.Direction == CashDirection.Out).Sum(m => m.Amount);
                    return new CashMethodSplit(
                        g.Key.MethodId,
                        g.Key.MethodName,
                        g.Any(m => m.IsCash),
                        Round(collected),
                        Round(refunded),
                        Round(collected - refunded),
                        g.Count());
                })
                .OrderByDescending(x => x.Net)
                .ThenBy(x => x.MethodName, StringComparer.Ordinal)
                .ToList();
    }

    public readonly record struct CashMovementLine(
        int? MethodId, string MethodName, bool IsCash, CashDirection Direction, decimal Amount);

    public sealed record CashMethodSplit(
        int? MethodId, string MethodName, bool IsCash,
        decimal Collected, decimal Refunded, decimal Net, int Count);
}
