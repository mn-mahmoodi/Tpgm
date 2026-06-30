namespace Infrastructure.Configurations
{
    public class QuerySettings
    {
        public int MaxFilterLength { get; set; } = 250;
        public int MaxSortLength { get; set; } = 120;
        public int MaxPageSize { get; set; } = 100;
        public int DefaultPageSize { get; set; } = 20;
    }
}