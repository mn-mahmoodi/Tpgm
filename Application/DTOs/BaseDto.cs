namespace Application.DTOs
{
    public class BaseDto<TKey>
    {
        public TKey Id { get; set; } = default!;
        public DateTime CreateDate { get; set; }
        public int CreatedBy { get; set; }
        public DateTime? ModifyDate { get; set; }
        public int? ModifiedBy { get; set; }
    }




}