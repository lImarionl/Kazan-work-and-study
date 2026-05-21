using Microsoft.EntityFrameworkCore;
using KazanWork.Api.Data;
using KazanWork.Api.Repositories.Tables;

namespace KazanWork.Api.Repositories;

public interface IPlaceRepository
{
    Task<IEnumerable<WorkStudyPlace>> GetAllPlacesAsync();
}

public class PlaceRepository : IPlaceRepository
{
    private readonly AppDbContext _context;

    public PlaceRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<WorkStudyPlace>> GetAllPlacesAsync()
    {
        return await _context.Places.ToListAsync();
    }
}
