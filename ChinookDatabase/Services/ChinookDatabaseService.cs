using ChinookDatabase.Models;

namespace ChinookDatabase.Services;

public class ChinookDatabaseService : IChinookDatabaseService
{
    public Task<IEnumerable<Track>> GetAllTracks()
    {
        throw new NotImplementedException();
    }

    public Task<IEnumerable<Track>> GetTop1000Tracks()
    {
        return Task.FromResult<IEnumerable<Track>>(new List<Track>{});
    }
}
