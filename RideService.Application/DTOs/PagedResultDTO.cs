namespace RideService.Application.DTOs
{
    public class PagedResultDTO<T>
    {
        public int Page { get; set; }

        public int PageSize { get; set; }

        public int Total { get; set; }

        public int TotalPages =>
            PageSize > 0
                ? (int)Math.Ceiling(
                    (double)Total / PageSize)
                : 0;

        public List<T> Data { get; set; }
            = new();
    }
}