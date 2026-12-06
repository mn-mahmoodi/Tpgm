using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Core.Entities
{
    public class AssetLocationHistoryEntity : BaseEntity
    {
        public int AssetId { get; set; }

        public int? LocationId { get; set; }

        [MaxLength(100)]
        public string? Code { get; set; }                       // کد مبتنی بر مکان (AKS)

        public int? HolderId { get; set; }                      // PeopleId

        public DateTime FromDate { get; set; }
        public DateTime? ToDate { get; set; }                    // null = جاری

        [MaxLength(1000)]
        public string? Remarks { get; set; }

        public virtual AssetEntity Asset { get; set; } = null!;
        public virtual LocationEntity? Location { get; set; }
        public virtual PeopleEntity? Holder { get; set; }
    }
}