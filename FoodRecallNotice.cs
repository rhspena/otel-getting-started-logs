public struct FoodRecallNotice
{
    public string? BrandName { get; set; }
    public string? ProductDescription { get; set; }    
    [LogPropertyIgnore]
    public string? ProductType { get; set; }
    public string? RecallReasonDescription { get; set; }    
    public string? CompanyName { get; set; }
}
