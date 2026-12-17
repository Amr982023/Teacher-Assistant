using System;
using Domain.Common;

namespace Domain.Models
{
    public enum DrawerSessionStatus
    {
        Open,
        Closed
    }

    /// <summary>
    /// One drawer session: the stretch of time between opening the box and counting it.
    ///
    /// This is the closing of LinguaCore, fitted to this codebase: a session starts
    /// with an opening balance derived from everything recorded before it, collects
    /// every movement made while it is open, and ends with a physical count. The
    /// difference between what was counted and what the ledger expects is the variance,
    /// and it stays on the record instead of being absorbed by the next session.
    ///
    /// A closed session is frozen. Corrections are new movements in the next open
    /// session, never edits to a closed one.
    /// </summary>
    public class DrawerSession : BaseEntity<int>
    {
        public DateTime OpenedAt { get; private set; }
        public int OpenedByUserId { get; private set; }
        public User? OpenedBy { get; private set; }

        /// <summary>Net of every movement recorded before this session opened (all methods).</summary>
        public decimal OpeningBalance { get; private set; }

        /// <summary>Net of every cash movement recorded before this session opened.</summary>
        public decimal OpeningCash { get; private set; }

        public DrawerSessionStatus Status { get; private set; } = DrawerSessionStatus.Open;

        public DateTime? ClosedAt { get; private set; }
        public int? ClosedByUserId { get; private set; }
        public User? ClosedBy { get; private set; }

        /// <summary>Opening + net of this session's movements, all methods. Frozen at close.</summary>
        public decimal? ExpectedClosing { get; private set; }

        /// <summary>OpeningCash + net of this session's cash movements. What should be in the box.</summary>
        public decimal? ExpectedCashClosing { get; private set; }

        /// <summary>The number the person counted in the box at close.</summary>
        public decimal? CountedCash { get; private set; }

        /// <summary>CountedCash - ExpectedCashClosing. Negative means the box is short.</summary>
        public decimal? Variance { get; private set; }

        public string? Notes { get; private set; }
        public string? CloseNotes { get; private set; }

        /// <summary>
        /// True when the session was created implicitly by the first movement of the day
        /// rather than opened deliberately. It still closes and reconciles normally.
        /// </summary>
        public bool IsAutoOpened { get; private set; }

        private DrawerSession() { }

        private DrawerSession(int openedByUserId, decimal openingBalance, decimal openingCash, bool isAutoOpened, string? notes)
        {
            OpenedAt = DateTime.UtcNow;
            OpenedByUserId = openedByUserId;
            OpeningBalance = openingBalance;
            OpeningCash = openingCash;
            Status = DrawerSessionStatus.Open;
            IsAutoOpened = isAutoOpened;
            Notes = notes;
        }

        public static Result<DrawerSession> Open(
            int openedByUserId, decimal openingBalance, decimal openingCash, bool isAutoOpened = false, string? notes = null)
        {
            if (openedByUserId <= 0)
                return Result<DrawerSession>.Failure("لا يمكن فتح صندوق بدون مستخدم.");

            return Result<DrawerSession>.Success(
                new DrawerSession(openedByUserId, openingBalance, openingCash, isAutoOpened, notes));
        }

        public Result<bool> Close(int closedByUserId, decimal expectedClosing, decimal expectedCashClosing,
            decimal countedCash, string? notes)
        {
            if (Status == DrawerSessionStatus.Closed)
                return Result<bool>.Failure("جلسة الصندوق مغلقة بالفعل.");

            if (countedCash < 0)
                return Result<bool>.Failure("النقد المعدود لا يمكن أن يكون سالباً.");

            Status = DrawerSessionStatus.Closed;
            ClosedAt = DateTime.UtcNow;
            ClosedByUserId = closedByUserId;
            ExpectedClosing = expectedClosing;
            ExpectedCashClosing = expectedCashClosing;
            CountedCash = countedCash;
            Variance = countedCash - expectedCashClosing;
            CloseNotes = notes;
            return Result<bool>.Success(true);
        }
    }
}
