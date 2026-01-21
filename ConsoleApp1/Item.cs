namespace ConsoleApp1;

public class Item : DocumentBase
{
    public string? Code { get; set; }
    public string? Description { get; set; }
    public double? CostPriceStandard { get; set; }
    public string? GLCostsDescription { get; set; }
    public double? GrossWeight { get; set; }
    public string? SalesVatCode { get; set; }
}
