using System;

namespace LeoLombard.WPF.Models
{
    // ========================================
    // Модель пользователя
    // ========================================
    public class User
    {
        public int UserID { get; set; }
        public int ID => UserID; // Алиас
        public string FullName { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
        public string PasswordHash { get; set; }
        public int RoleID { get; set; }
        public string RoleName { get; set; }
        public DateTime CreatedDate { get; set; }
        public bool IsActive { get; set; }
    }

    public class Role
    {
        public int RoleID { get; set; }
        public string RoleName { get; set; }
        public string Description { get; set; }
    }

    public class Customer
    {
        public int CustomerID { get; set; }
        public string FullName { get; set; }
        public string Phone { get; set; }
        public string Email { get; set; }
        public DateTime RegistrationDate { get; set; }
        public string Status { get; set; }
        public string Notes { get; set; }
    }

    public class PassportData
    {
        public int PassportID { get; set; }
        public int CustomerID { get; set; }
        public string PassportSeries { get; set; }
        public string PassportNumber { get; set; }
        public DateTime IssuedDate { get; set; }
        public DateTime? ExpiryDate { get; set; }
        public string IssuedBy { get; set; }
    }

    public class ItemCategory
    {
        public int CategoryID { get; set; }
        public string CategoryName { get; set; }
        public string Description { get; set; }
    }

    public class ItemStatus
    {
        public int StatusID { get; set; }
        public string StatusName { get; set; }
        public string Description { get; set; }
    }

    // ========================================
    // Models/PawnItem.cs - Залоговый предмет
    // ========================================
    public class PawnItem
    {
        public int ItemID { get; set; }
        public int ID => ItemID; // Алиас для совместимости с кодом

        public int CustomerID { get; set; }
        public int CategoryID { get; set; }
        public int StatusID { get; set; }
        public string Description { get; set; }
        public decimal EstimatedValue { get; set; }
        public string Condition { get; set; }
        public string Photo { get; set; }
        public DateTime ReceivedDate { get; set; }
        public string Notes { get; set; }

        // Для отображения связанных данных
        public string CustomerName { get; set; }
        public string CategoryName { get; set; }
        public string StatusName { get; set; }

        // --- НОВЫЕ СВОЙСТВА ДЛЯ ТЗ F3 ---
        public bool IsExpensive => EstimatedValue > 1000;
        public decimal OldPrice => EstimatedValue * 1.2m;
    }

    public class Loan
    {
        public int LoanID { get; set; }
        public int ItemID { get; set; }
        public int CustomerID { get; set; }
        public decimal Amount { get; set; }
        public decimal InterestRate { get; set; }
        public int Term_Days { get; set; }
        public DateTime IssuedDate { get; set; }
        public DateTime DueDate { get; set; }
        public string Status { get; set; }
        public decimal TotalAmount { get; set; }

        // Для отображения
        public string CustomerName { get; set; }
        public string ItemDescription { get; set; }
        public int DaysRemaining { get; set; }
    }

    public class Payment
    {
        public int PaymentID { get; set; }
        public int LoanID { get; set; }
        public decimal Amount { get; set; }
        public DateTime PaymentDate { get; set; }
        public string PaymentType { get; set; }
        public string Notes { get; set; }
    }

    public class Contract
    {
        public int ContractID { get; set; }
        public string ContractNumber { get; set; }
        public int CustomerID { get; set; }
        public int ItemID { get; set; }
        public int LoanID { get; set; }
        public int ContractStatusID { get; set; }
        public string ContractType { get; set; }
        public DateTime CreatedDate { get; set; }
        public DateTime? SignedDate { get; set; }
        public DateTime? ExpiryDate { get; set; }
        public string Terms { get; set; }

        // Для отображения
        public string CustomerName { get; set; }
        public string ItemDescription { get; set; }
        public string StatusName { get; set; }
    }

    public class ContractStatus
    {
        public int ContractStatusID { get; set; }
        public string StatusName { get; set; }
        public string Description { get; set; }
    }

    public class OperationLog
    {
        public int LogID { get; set; }
        public int UserID { get; set; }
        public string OperationType { get; set; }
        public string TableName { get; set; }
        public int? RecordID { get; set; }
        public string OldValue { get; set; }
        public string NewValue { get; set; }
        public DateTime OperationDate { get; set; }
        public string Description { get; set; }

        // Для отображения
        public string UserName { get; set; }
    }

    public class AuthToken
    {
        public int UserID { get; set; }
        public string FullName { get; set; }
        public string Email { get; set; }
        public int RoleID { get; set; }
        public string RoleName { get; set; }
        public DateTime LoginTime { get; set; }
    }
}
