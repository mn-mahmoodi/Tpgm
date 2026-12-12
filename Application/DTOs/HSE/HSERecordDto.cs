using Core.Enums;

namespace Application.DTOs.HSE
{
    public class HSERecordDto : BaseDto
    {
        public int PeopleId { get; set; }
        public string? PeopleFullName { get; set; }

        public int SafetyOfficerId { get; set; }
        public string? SafetyOfficerName { get; set; }

        public DateTime RecordDate { get; set; }
        public DateTime Month { get; set; }

        public bool HelmetCompliant { get; set; }
        public bool SafetyShoesCompliant { get; set; }
        public bool HeadphonesCompliant { get; set; }
        public bool WorkClothesCompliant { get; set; }

        public string Comments { get; set; } = string.Empty;
        public int StatusId { get; set; }
        public string? StatusName { get; set; }
    }

    public class HSERecordListDto : BaseDto
    {
        public string? PeopleFullName { get; set; }
        public DateTime RecordDate { get; set; }
        public DateTime Month { get; set; }
        public bool HelmetCompliant { get; set; }
        public bool SafetyShoesCompliant { get; set; }
        public bool HeadphonesCompliant { get; set; }
        public bool WorkClothesCompliant { get; set; }
        public string? StatusName { get; set; }
    }

    public class HSERecordCreateDto
    {
        public int PeopleId { get; set; }
        public int SafetyOfficerId { get; set; }
        public DateTime RecordDate { get; set; }
        public DateTime Month { get; set; }
        public bool HelmetCompliant { get; set; }
        public bool SafetyShoesCompliant { get; set; }
        public bool HeadphonesCompliant { get; set; }
        public bool WorkClothesCompliant { get; set; }
        public string Comments { get; set; } = string.Empty;
        public int StatusId { get; set; }
    }

    public class HSERecordUpdateDto
    {
        public int PeopleId { get; set; }
        public int SafetyOfficerId { get; set; }
        public DateTime RecordDate { get; set; }
        public DateTime Month { get; set; }
        public bool HelmetCompliant { get; set; }
        public bool SafetyShoesCompliant { get; set; }
        public bool HeadphonesCompliant { get; set; }
        public bool WorkClothesCompliant { get; set; }
        public string Comments { get; set; } = string.Empty;
        public int StatusId { get; set; }
    }
}
