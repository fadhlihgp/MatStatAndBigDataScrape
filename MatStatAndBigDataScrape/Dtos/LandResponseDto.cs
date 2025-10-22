namespace MatStatAndBigDataScrape.Dtos;

public class LandResponseDto
{
    public int Total { get; set; }
    public List<LandResponseDetail> Data { get; set; } = new List<LandResponseDetail>();
    public class LandResponseDetail
    {
        public string Id { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public decimal Price { get; set; }
        public string PriceDisplay { get; set; }
        public string CityId { get; set; }
        public string CityName { get; set; }
        public string SubdistrictId { get; set; }
        public string SubdistrictName { get; set; }
        public string SurfaceArea { get; set; }
        public string? CertificateType { get; set; }
    }
}