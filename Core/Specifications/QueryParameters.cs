namespace Core.Specifications
{
    public class QueryParameters
    {
        private const int MaxPageSize = 100;
        private int _pageSize = 20;
        private string? _filter;

        public int Page { get; set; } = 1;
        public int PageSize
        {
            get => _pageSize;
            set => _pageSize = value > MaxPageSize ? MaxPageSize : value;
        }
        public string? Filter 
        { 
            get => _filter ?? Search; 
            set => _filter = value; 
        }
        public string? Search { get; set; }
        public string? Sort { get; set; }
        public string? Include { get; set; }
    }

    public class PagedResult<T>
    {
        public IEnumerable<T> Data { get; set; } = new List<T>();
        public int Page { get; set; }
        public int PageSize { get; set; }
        public int TotalCount { get; set; }
        public int TotalPages => (int)Math.Ceiling(TotalCount / (double)PageSize);
    }

    public class FileDownloadResult
    {
        public byte[] FileContent { get; set; } = Array.Empty<byte>();
        public string ContentType { get; set; } = string.Empty;
        public string FileName { get; set; } = string.Empty;
    }
}