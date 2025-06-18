namespace Stagetrack.SharedKernel.DTOs;

public class InventoryQueryParameters
{
    private int _page = 1;
    private int _pageSize = 50;
    private const int MaxPageSize = 100;

    public int Page
    {
        get => _page;
        set => _page = value > 0 ? value : 1;
    }

    public int PageSize
    {
        get => _pageSize;
        set => _pageSize = value > 0 && value <= MaxPageSize ? value : 50;
    }

    public Guid? CompanyId { get; set; }
    public bool? IsActive { get; set; }
    public string? Sku { get; set; }
    public string? Name { get; set; }
} 