using System.ComponentModel.DataAnnotations;

namespace SmartAdaptiveLearningPlatform.Common
{
    public class PaginationParameters
{
    private const int MaxPageSize = 50;
    private int _pageSize = 10;
    private int _pageNumber = 1; // Default value is 1

    [Range(1, int.MaxValue, ErrorMessage = "Page Number must be greater than 0")]
    public int PageNumber 
    { 
        get => _pageNumber; 
        set => _pageNumber = value <= 0 ? 1 : value; 
    }

    [Range(1, MaxPageSize, ErrorMessage = "Page Size must be between 1 and 50")]
    public int PageSize
    {
        get => _pageSize;
        set => _pageSize = value <= 0 ? 10 : (value > MaxPageSize ? MaxPageSize : value);
    }
}
}
