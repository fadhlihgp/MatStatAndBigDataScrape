using System.Text.Json.Serialization;

namespace MatStatAndBigDataScrape.Dtos;

public class OlxResponseApi
{
    [JsonPropertyName("data")]
    public List<DetailData> Data { get; set; }
    public class DetailData
    {
        [JsonPropertyName("id")]
        public string Id { get; set; }
        
        [JsonPropertyName("description")]
        public string Description { get; set; }
        
        [JsonPropertyName("title")]
        public string Title { get; set; }
        
        [JsonPropertyName("price")]
        public PriceInfo Price { get; set; }
        
        [JsonPropertyName("locations_resolved")]
        public LocationInfo LocationResolved { get; set; }
        
        [JsonPropertyName("parameters")]
        public List<ParameterInfo> Parameters { get; set; }
    }
    public class PriceInfo
    {
        [JsonPropertyName("value")]
        public PriceValue Value { get; set; }
        public class PriceValue
        {
            [JsonPropertyName("raw")]
            public decimal Raw { get; set; }
            
            [JsonPropertyName("display")]
            public string Display { get; set; }
        }
    }
    
    public class LocationInfo
    {
        [JsonPropertyName("ADMIN_LEVEL_3_id")]
        public string AdminLevel3Id { get; set; }
        
        [JsonPropertyName("ADMIN_LEVEL_3_name")]
        public string AdminLevel3Name { get; set; }
        
        [JsonPropertyName("SUBLOCALITY_LEVEL_1_id")]
        public string SublocalityLevel1Id { get; set; }
        
        [JsonPropertyName("SUBLOCALITY_LEVEL_1_name")]
        public string SublocalityLevel1Name { get; set; }

    }
    
    public class ParameterInfo
    {
        [JsonPropertyName("key")]
        public string Key { get; set; }
        
        [JsonPropertyName("value")]
        public string Value { get; set; }
        
        [JsonPropertyName("value_name")]
        public string ValueName { get; set; }
        
        [JsonPropertyName("absoluteValue")]
        public string AbsoluteValue { get; set; }
        
        [JsonPropertyName("key_name")]
        public string KeyName { get; set; }
        
        [JsonPropertyName("formatted_value")]
        public string FormattedValue { get; set; }
    }
    
}