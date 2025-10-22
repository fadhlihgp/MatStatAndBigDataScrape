using System.Net;
using MatStatAndBigDataScrape.Dtos;
using MatStatAndBigDataScrape.Helper;

namespace MatStatAndBigDataScrape.Services;

public class OlxService
{
    private IHttpClientFactory _httpClientFactory;

    public OlxService(IHttpClientFactory httpClientFactory)
    {
        _httpClientFactory = httpClientFactory;
    }

    public async Task<object> ScrapeData(int from = 1, int to = 5)
    {
        // Implement your scraping logic here
        var responseValue = new LandResponseDto();
        var iterateNumbers = Enumerable.Range(from, to).ToList();
        
        try
        {
            var handler = new HttpClientHandler
            {
                AutomaticDecompression = DecompressionMethods.GZip | DecompressionMethods.Deflate
            };
            
            var client = new HttpClient(handler);
            client.DefaultRequestHeaders.Add("referer", "https://www.olx.co.id/bekasi-kota_g4000020/tanah_c4827");
            client.DefaultRequestHeaders.Add("sec-ch-ua-platform", "\"Windows\"");
            client.DefaultRequestHeaders.Add("sec-fetch-dest", "empty");
            client.DefaultRequestHeaders.Add("sec-fetch-mode", "cors");
            client.DefaultRequestHeaders.Add("sec-fetch-site", "same-origin");
            client.DefaultRequestHeaders.Add("user-agent", "Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/141.0.0.0 Safari/537.36");
            client.DefaultRequestHeaders.Add("x-panamera-fingerprint", "10618caf79f352500d76246762f1cfb2#1746951471899");
            client.DefaultRequestHeaders.Add("User-Agent", 
                "Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/120.0.0.0 Safari/537.36");
            client.DefaultRequestHeaders.Add("Accept", "application/json");
            
            // Process in batches of 10 to avoid rate limiting
            var batchSize = 10;
            var allResults = new List<List<LandResponseDto.LandResponseDetail>>();
            
            for (int i = 0; i < iterateNumbers.Count; i += batchSize)
            {
                var batch = iterateNumbers.Skip(i).Take(batchSize).ToList();
                Console.WriteLine($"Processing batch {(i / batchSize) + 1} (pages {batch.First()} to {batch.Last()})...");
                
                // Create tasks for current batch
                var tasks = batch.Select(async pageNumber =>
                {
                    var pageData = new List<LandResponseDto.LandResponseDetail>();
                    
                    try
                    {
                        var response = await client.GetAsync($"https://www.olx.co.id/api/relevance/v4/search?category=4827&facet_limit=20&page={pageNumber}&location=4000020&location_facet_limit=20&platform=web-desktop&p_certificate=shm-sertifikathakmilik%2Chgb-hakgunabangun%2Clainnyappjbgirikadatdll&relaxedFilters=true&type=dijual&user=196be6bf1d7x2cd2d51b");
                        response.EnsureSuccessStatusCode();
                        var data = await response.Content.ReadAsStringAsync();
                        var jsonData = System.Text.Json.JsonSerializer.Deserialize<OlxResponseApi>(data);
                        
                        if (jsonData == null || jsonData.Data == null)
                        {
                            Console.WriteLine($"Page {pageNumber}: No data returned");
                            return pageData;
                        }
                        
                        foreach (var item in jsonData.Data)
                        {
                            if (!string.Equals(item.LocationResolved.AdminLevel3Name, "Bekasi Kota", StringComparison.OrdinalIgnoreCase)) continue;
                            var price = item.Price.Value.Raw;
                            var landResponse = new LandResponseDto.LandResponseDetail()
                            {
                                Id = item.Id,
                                Title = item.Title,
                                Description = item.Description,
                                Price = item.Price.Value.Raw,
                                PriceDisplay = item.Price.Value.Display,
                                CityId = item.LocationResolved.AdminLevel3Id,
                                CityName = item.LocationResolved.AdminLevel3Name,
                                SubdistrictId = item.LocationResolved.SublocalityLevel1Id,
                                SubdistrictName = item.LocationResolved.SublocalityLevel1Name
                            };
                            
                            var surfaceAreaParam = item.Parameters
                                .FirstOrDefault(p => p.Key.Equals("p_sqr_land", StringComparison.OrdinalIgnoreCase));
                            if (surfaceAreaParam == null) continue;

                            if (price < 50000000)
                            {
                                var priceTotal = price * Convert.ToDecimal(surfaceAreaParam.FormattedValue);
                                landResponse.Price = priceTotal;
                                landResponse.PriceDisplay = $"Rp {priceTotal:N0}".Replace(",",".");
                            }
                            
                            landResponse.SurfaceArea = surfaceAreaParam.FormattedValue;
                            
                            var certificateTypeParam = item.Parameters
                                .FirstOrDefault(p => p.Key.Equals("p_certificate", StringComparison.OrdinalIgnoreCase));
                            if (certificateTypeParam != null)
                            {
                                landResponse.CertificateType = certificateTypeParam.FormattedValue;
                            }
                            
                            pageData.Add(landResponse);
                        }
                        
                        Console.WriteLine($"Page {pageNumber}: Successfully fetched {pageData.Count} items");
                    }
                    catch (Exception e)
                    {
                        Console.WriteLine($"Page {pageNumber}: Failed - {e.Message}");
                        // Return empty list, don't add failed data
                    }
                    
                    return pageData;
                }).ToList();
                
                // Wait for all tasks in current batch to complete
                var batchResults = await Task.WhenAll(tasks);
                
                // Add successful results to all results
                foreach (var pageResults in batchResults)
                {
                    if (pageResults.Count > 0)
                    {
                        allResults.Add(pageResults);
                    }
                }
                
                // Add delay after each batch except the last one
                if (i + batchSize < iterateNumbers.Count)
                {
                    Console.WriteLine("Waiting 1 minute before next batch to avoid rate limiting...");
                    await Task.Delay(TimeSpan.FromMinutes(1));
                }
            }
            
            // Aggregate all successful results into responseValue.Data
            foreach (var pageResults in allResults)
            {
                responseValue.Data.AddRange(pageResults);
            }
            
            Console.WriteLine($"Total items collected: {responseValue.Data.Count}");
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            throw;
        }
        
        responseValue.Total = responseValue.Data.Count;
        
        var dateTimeNow = DateTime.Now.ToString("yyyyMMdd_HHmmss");
        
        var fileBytes = ExcelHelper.ExportListToExcel(responseValue.Data, "Sheet1");
        var exportedFilePath = Path.Combine(Directory.GetCurrentDirectory(), "ExportedFile", $"OlxDataTanah-{dateTimeNow}.xlsx");
        
        await File.WriteAllBytesAsync(exportedFilePath, fileBytes);
        
        Console.WriteLine($"Data exported to: {exportedFilePath}");
        
        return responseValue;
    }
}