using Core.Entities.Asset;
using Core.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.DTOs.Asset
{
    namespace Application.DTOs.Loan
    {
        public class LoanTransactionDto : BaseDto
        {
            public int? AssetId { get; set; }
            public string? AssetNumber { get; set; }
            public string? AssetTitle { get; set; }

            public int? CatalogId { get; set; }
            public string? CatalogCode { get; set; }
            public string? CatalogTitle { get; set; }

            public decimal Quantity { get; set; }

            public int PeopleId { get; set; }
            public string? PeopleFullName { get; set; }

            public int? WorkOrderId { get; set; }
            public string? WorkOrderNumber { get; set; }

            public DateTime CheckOutDate { get; set; }
            public DateTime? DueDate { get; set; }
            public DateTime? ReturnDate { get; set; }

            public LoanStatus Status { get; set; }
            public string? StatusName { get; set; }

            public int RenewalCount { get; set; }
            public decimal? LateFee { get; set; }
            public decimal? DamageFee { get; set; }
            public decimal? OtherFee { get; set; }
            public bool FeesPaid { get; set; }

            public Condition? CheckOutCondition { get; set; }
            public Condition? CheckInCondition { get; set; }

            public int? IssuedById { get; set; }
            public string? IssuedByName { get; set; }
            public int? ReceivedById { get; set; }
            public string? ReceivedByName { get; set; }
        }

        public class LoanTransactionListDto : BaseDto
        {
            public string? AssetNumber { get; set; }
            public string? CatalogTitle { get; set; }
            public string? PeopleFullName { get; set; }
            public string? WorkOrderNumber { get; set; }
            public DateTime CheckOutDate { get; set; }
            public DateTime? DueDate { get; set; }
            public LoanStatus Status { get; set; }
            public string? StatusName { get; set; }
        }

        public class CreateLoanTransactionDto
        {
            public int? AssetId { get; set; }
            public int? CatalogId { get; set; }
            public decimal Quantity { get; set; } = 1;
            public int PeopleId { get; set; }
            public int? WorkOrderId { get; set; }
            public DateTime CheckOutDate { get; set; } = DateTime.UtcNow;
            public DateTime? DueDate { get; set; }
            public Condition? CheckOutCondition { get; set; }
            public string? Notes { get; set; }
        }

        public class UpdateLoanTransactionDto
        {
            public DateTime? ReturnDate { get; set; }
            public LoanStatus Status { get; set; }
            public Condition? CheckInCondition { get; set; }
            public int RenewalCount { get; set; }
            public decimal? LateFee { get; set; }
            public decimal? DamageFee { get; set; }
            public decimal? OtherFee { get; set; }
            public bool FeesPaid { get; set; }
            public string? Notes { get; set; }
        }
    }
}
