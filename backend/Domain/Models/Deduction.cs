using System;
using Domain.Common;

namespace Domain.Models
{
    public class Deduction : BaseEntity<int>
    {
        public string Name { get; private set; }
        public string? Description { get; private set; }
        public decimal Amount { get; private set; }
        public DateTime DateTime { get; private set; }

        // Optional — a deduction can be a general center expense (both null),
        // or linked to a specific student and/or group (e.g. a refund).
        public int? StudentId { get; private set; }
        public Student? Student { get; private set; }
        public int? GroupId { get; private set; }
        public Group? Group { get; private set; }

        private Deduction() { }

        private Deduction(string name, string? description, decimal amount, Student? student, Group? group)
        {
            Name = name;
            Description = description;
            Amount = amount;
            DateTime = DateTime.UtcNow;
            Student = student;
            StudentId = student?.Id;
            Group = group;
            GroupId = group?.Id;
        }

        public static Result<Deduction> Create(
            string name, string? description, decimal amount, Student? student = null, Group? group = null)
        {
            if (string.IsNullOrWhiteSpace(name))
                return Result<Deduction>.Failure("Deduction name is required.");
            if (amount <= 0)
                return Result<Deduction>.Failure("Amount must be greater than zero.");

            return Result<Deduction>.Success(new Deduction(name, description, amount, student, group));
        }
    }
}