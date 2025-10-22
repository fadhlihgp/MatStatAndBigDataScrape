using MatStatAndBigDataScrape.Services;
using Microsoft.AspNetCore.Mvc;

namespace MatStatAndBigDataScrape.Controllers;

[ApiController]
[Route("api/scrape")]
public class ScrappingController : ControllerBase
{
    private OlxService _olxService;

    public ScrappingController(OlxService olxService)
    {
        _olxService = olxService;
    }

    [HttpGet("olx")]
    public async Task<IResult> ScrapeOlxData(int from = 1, int to = 10)
    {
        var data = await _olxService.ScrapeData(from, to);
        return Results.Ok(data);
    }
}