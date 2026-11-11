using Application.DTOs.Library;
using Application.Interfaces.Common;
using AutoMapper;
using Core.Entities;
using Core.Enums;

namespace Application.Mappings
{
    public class LibraryProfile : Profile
    {
        public LibraryProfile(IEnumLabelProvider labels)
        {
            // ===== Member =====
            CreateMap<MemberEntity, MemberDto>()
                .ForMember(d => d.PersonId, o => o.MapFrom(s => s.PeopleId))
                .ForMember(d => d.JoinDate, o => o.MapFrom(s => s.MembershipStart))
                .ForMember(d => d.ExpiryDate, o => o.MapFrom(s => s.MembershipEnd))
                .ForMember(d => d.WarehouseId, o => o.MapFrom(s => s.AssignedWarehouseId))
                .ForMember(d => d.PersonName, o => o.MapFrom(s => s.People != null ? s.People.Name : null))
                .ForMember(d => d.PersonLastName, o => o.MapFrom(s => s.People != null ? s.People.LastName : null))
                .ForMember(d => d.Email, o => o.MapFrom(s => s.People != null ? s.People.Email : null))
                .ForMember(d => d.Phone, o => o.MapFrom(s => s.People != null ? s.People.Phone : null))
                .ForMember(d => d.WarehouseName, o => o.MapFrom(s => s.AssignedWarehouse != null ? s.AssignedWarehouse.Name : null))
                .ForMember(d => d.MemberTypeName, o => o.MapFrom(s => labels.GetTitle(s.MemberType)))
                .ForMember(d => d.StatusName, o => o.MapFrom(s => labels.GetTitle(s.Status)))
                .ForMember(d => d.CurrentFineAmount, o => o.MapFrom(s => s.TotalFinesBalance))
                .ForMember(d => d.MaxFineLimit, o => o.Ignore())
                .ForMember(d => d.CanBorrow, o => o.Ignore())
                .ForMember(d => d.Notes, o => o.Ignore());

            CreateMap<MemberDto, MemberEntity>()
                .ForMember(d => d.PeopleId, o => o.MapFrom(s => s.PersonId))
                .ForMember(d => d.MembershipStart, o => o.MapFrom(s => s.JoinDate))
                .ForMember(d => d.MembershipEnd, o => o.MapFrom(s => s.ExpiryDate))
                .ForMember(d => d.AssignedWarehouseId, o => o.MapFrom(s => s.WarehouseId))
                .ForMember(d => d.People, o => o.Ignore())
                .ForMember(d => d.AssignedWarehouse, o => o.Ignore())
                .ForMember(d => d.Transactions, o => o.Ignore())
                .ForMember(d => d.Reservations, o => o.Ignore())
                .ForMember(d => d.Fines, o => o.Ignore())
                .ForMember(d => d.BorrowingPolicies, o => o.Ignore());

            // ===== Fine =====
            CreateMap<FineEntity, FineDto>()
                .ForMember(d => d.MemberName, o => o.MapFrom(s =>
                    s.Member != null && s.Member.People != null
                        ? s.Member.People.Name + " " + s.Member.People.LastName
                        : null))
                .ForMember(d => d.AssetNumber, o => o.MapFrom(s => s.Asset != null ? s.Asset.AssetNumber : null))
                .ForMember(d => d.Balance, o => o.MapFrom(s => s.Amount - s.AmountPaid))
                .ForMember(d => d.FineTypeName, o => o.MapFrom(s => labels.GetTitle(s.FineType)));

            CreateMap<FineDto, FineEntity>()
                .ForMember(d => d.Member, o => o.Ignore())
                .ForMember(d => d.Asset, o => o.Ignore())
                .ForMember(d => d.Transaction, o => o.Ignore())
                .ForMember(d => d.WaivedBy, o => o.Ignore());

            // ===== Reservation =====
            CreateMap<ReservationEntity, ReservationDto>()
                .ForMember(d => d.CatalogItemId, o => o.MapFrom(s => s.CatalogId))
                .ForMember(d => d.AssetId, o => o.MapFrom(s => s.PhysicalAssetId))
                .ForMember(d => d.MemberName, o => o.MapFrom(s =>
                    s.Member != null && s.Member.People != null
                        ? s.Member.People.Name + " " + s.Member.People.LastName
                        : null))
                .ForMember(d => d.CatalogItemCode, o => o.MapFrom(s => s.Catalog != null ? s.Catalog.Code : null))
                .ForMember(d => d.CatalogItemTitle, o => o.MapFrom(s => s.Catalog != null ? s.Catalog.Title : null))
                .ForMember(d => d.AssetNumber, o => o.MapFrom(s => s.Asset != null ? s.Asset.AssetNumber : null))
                .ForMember(d => d.StatusName, o => o.MapFrom(s => labels.GetTitle(s.Status)));

            CreateMap<ReservationDto, ReservationEntity>()
                .ForMember(d => d.CatalogId, o => o.MapFrom(s => s.CatalogItemId))
                .ForMember(d => d.PhysicalAssetId, o => o.MapFrom(s => s.AssetId))
                .ForMember(d => d.Member, o => o.Ignore())
                .ForMember(d => d.Catalog, o => o.Ignore())
                .ForMember(d => d.Asset, o => o.Ignore());

            // ===== BorrowingPolicy =====
            CreateMap<BorrowingPolicyEntity, BorrowingPolicyDto>()
                .ForMember(d => d.CatalogItemTitle, o => o.MapFrom(s => s.CatalogItem != null ? s.CatalogItem.Title : null))
                .ForMember(d => d.CategoryName, o => o.MapFrom(s => s.Category != null ? s.Category.Name : null))
                .ForMember(d => d.ApplicableMemberType, o => o.MapFrom(s => s.MemberType))
                .ForMember(d => d.ApplicableMemberTypeName, o => o.MapFrom(s =>
                    s.MemberType.HasValue ? labels.GetTitle(s.MemberType.Value) : null))
                .ForMember(d => d.BorrowDurationDays, o => o.MapFrom(s => s.BorrowingPeriodDays))
                .ForMember(d => d.GracePeriodDays, o => o.MapFrom(s => s.ReservationHoldDays))
                .ForMember(d => d.FinePerDay, o => o.MapFrom(s => s.DailyLateFee))
                .ForMember(d => d.MaxFineAmount, o => o.MapFrom(s => s.MaxLateFee))
                .ForMember(d => d.Name, o => o.MapFrom(s =>
                    s.CatalogItem != null ? s.CatalogItem.Title :
                    (s.Category != null ? s.Category.Name : "Default")))
                .ForMember(d => d.Description, o => o.Ignore())
                .ForMember(d => d.IsActive, o => o.MapFrom(s => true))
                .ForMember(d => d.Priority, o => o.MapFrom(s => 0));

            CreateMap<BorrowingPolicyDto, BorrowingPolicyEntity>()
                .ForMember(d => d.MemberType, o => o.MapFrom(s => s.ApplicableMemberType))
                .ForMember(d => d.BorrowingPeriodDays, o => o.MapFrom(s => s.BorrowDurationDays))
                .ForMember(d => d.ReservationHoldDays, o => o.MapFrom(s => s.GracePeriodDays))
                .ForMember(d => d.DailyLateFee, o => o.MapFrom(s => s.FinePerDay))
                .ForMember(d => d.MaxLateFee, o => o.MapFrom(s => s.MaxFineAmount))
                .ForMember(d => d.CatalogItem, o => o.Ignore())
                .ForMember(d => d.Category, o => o.Ignore());
        }
    }
}