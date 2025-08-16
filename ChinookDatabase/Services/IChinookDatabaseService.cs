using ChinookDatabase.Models;

namespace ChinookDatabase.Services;

public interface IChinookDatabaseService
{
    Task<IEnumerable<Track>> GetAllTracks();
    Task<IEnumerable<Track>> GetTop1000Tracks();
}
