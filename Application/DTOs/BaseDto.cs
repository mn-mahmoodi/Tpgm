namespace Application.DTOs
{
    public class BaseDto
    {
        public int Id { get; set; }
        public DateTime CreateDate { get; set; }
        public int CreatedById { get; set; }
        public DateTime? ModifyDate { get; set; }
        public int? ModifiedById { get; set; }
        public string? CreatedByName { get; set; }
        public string? CreatedByPeopleName { get; set; }
        public string? ModifiedByName { get; set; }
        public string? ModifiedByPeopleName { get; set; }
    }

    public class BaseDto<TKey>
    {
        public TKey Id { get; set; } = default!;
        public DateTime CreateDate { get; set; }
        public int CreatedById { get; set; }
        public DateTime? ModifyDate { get; set; }
        public int? ModifiedById { get; set; }
        public string? CreatedByName { get; set; }
        public string? CreatedByPeopleName { get; set; }
        public string? ModifiedByName { get; set; }
        public string? ModifiedByPeopleName { get; set; }
    }
}
