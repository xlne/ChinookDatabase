using ChinookDatabase.Database;
using ChinookDatabase.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Swashbuckle.AspNetCore.Annotations;

namespace ChinookDatabase.Controllers;

[ApiController]
[Route("[controller]")]
public class TracksController : ControllerBase 
{
    private readonly ChinookDbContext _context;

    public TracksController(ChinookDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    [SwaggerOperation(Summary = "Gets all rows from Tracks")]
    [SwaggerResponse(200, "Tracks found")]
    [SwaggerResponse(404, "Tracks not found")]
    public async Task<ActionResult<IEnumerable<Track>>> GetTracks()
    {
        return await _context.Track.ToListAsync();
    }

    [HttpGet("GetTop100")]
    [SwaggerOperation(Summary = "Get top 100 rows from Tracks")]
    [SwaggerResponse(200, "Tracks found")]
    [SwaggerResponse(404, "Tracks not found")]
    public async Task<ActionResult<IEnumerable<Track>>> GetTop100()
    {
        var listTop100 = (from tracks in _context.Track
                          select tracks).Take(100);
        
        return await listTop100.ToListAsync();
    }
}
