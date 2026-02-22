namespace DocumentManagemenet.Core.Common.Base;

public class PaginationRequest
{
    public PaginationRequest(int? _pageSize, int? _pageNumber)
    {
        pageNumber = _pageNumber.IsNullOrLessOrEqToZero() ? 1 : _pageNumber;
        pageSize = _pageSize.IsNullOrLessOrEqToZero() ? 20 : _pageSize;
    }
    public int? pageSize { get; set; }
    public int? pageNumber { get; set; }
}
public class PaginationResponse
{
    public PaginationResponse(int? _totalItemCount, int? _itemsPerPage, int? _currentPage)
    {
        totalItemCount = _totalItemCount;
        itemsPerPage = _itemsPerPage;
        currentPage = _currentPage;
        totalPage = GetTotalPage(totalItemCount, itemsPerPage);
    }
    public int? totalItemCount { get; set; } = null;
    public int? itemsPerPage { get; set; } = null;
    public int? currentPage { get; set; } = null;
    public int? totalPage { get; set; } = null;
    private int GetTotalPage(int? totalItemCount, int? itemsPerPage)
    {
        if (itemsPerPage == null || itemsPerPage <= 0)
            return totalItemCount.Value;
        if (totalItemCount > 0 && totalItemCount <= itemsPerPage)
            return 1;
        var result = Math.Ceiling((decimal)(totalItemCount / itemsPerPage));
        return (int)result;
    }
}
