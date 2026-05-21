using Microsoft.EntityFrameworkCore;
using KazanWork.Api.Data;
using KazanWork.Api.Repositories.Tables;

namespace KazanWork.Api.Repositories;

public interface IFavoriteRepository
{
    Task<IEnumerable<Favorite>> GetUserFavoritesAsync(int userId);
    Task<bool> AddAsync(Favorite favorite);
    Task<bool> RemoveAsync(int userId, int placeId);
    Task<bool> IsFavoriteAsync(int userId, int placeId);
}

public class FavoriteRepository : IFavoriteRepository
{
    private readonly AppDbContext _context;

    public FavoriteRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<Favorite>> GetUserFavoritesAsync(int userId)
    {
        return await _context.Favorites
            .Include(f => f.Place)
            .Where(f => f.UserId == userId)
            .ToListAsync();
    }

    public async Task<bool> AddAsync(Favorite favorite)
    {
        if (await IsFavoriteAsync(favorite.UserId, favorite.PlaceId))
            return false;

        await _context.Favorites.AddAsync(favorite);
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> RemoveAsync(int userId, int placeId)
    {
        var favorite = await _context.Favorites
            .FirstOrDefaultAsync(f => f.UserId == userId && f.PlaceId == placeId);

        if (favorite == null) return false;

        _context.Favorites.Remove(favorite);
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> IsFavoriteAsync(int userId, int placeId)
    {
        return await _context.Favorites.AnyAsync(f => f.UserId == userId && f.PlaceId == placeId);
    }
}
