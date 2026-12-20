namespace Application.DTOs.Responses;

/// <summary>Аналог ListResponse із пагінацією (у стилі SharedKernel.Responses).</summary>
public record PagedResponse<T>
{
    public List<T>? Data { get; init; }
    public int Page { get; init; }
    public int PageSize { get; init; }
    public long TotalCount { get; init; }
    public int TotalPages => PageSize == 0 ? 0 : (int)Math.Ceiling(TotalCount / (double)PageSize);
    public string? Error { get; init; }
    public bool IsSuccess => Error == null;

    public static PagedResponse<T> Success(List<T> data, int page, int pageSize, long totalCount) =>
        new() { Data = data, Page = page, PageSize = pageSize, TotalCount = totalCount };

    public static PagedResponse<T> Failure(string error) => new() { Error = error };
}
