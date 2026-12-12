namespace Application.DTOs.Common
{
    public class EnumItemDto
    {
        public string Name { get; set; } = string.Empty;
        public List<EnumValueDto> Values { get; set; } = new();
    }

    public class EnumValueDto
    {
        public int Value { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Label { get; set; } = string.Empty;
    }
}
