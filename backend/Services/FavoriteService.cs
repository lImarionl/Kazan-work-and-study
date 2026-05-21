using KazanWork.Api.Common;
using KazanWork.Api.Repositories;
using KazanWork.Api.Repositories.Tables;
using KazanWork.Api.Services.Identity;

namespace KazanWork.Api.Services;

public interface IFavoriteService
{
    Task<Result<IEnumerable<WorkStudyPlace>>> GetMyFavoritesAsync();
    Task<Result> ToggleFavoriteAsync(int placeId);
    Task<Result<string>> CompareWithAiAsync();
}

public class FavoriteService : IFavoriteService
{
    private readonly IFavoriteRepository _favoriteRepository;
    private readonly ICurrentUserService _currentUserService;

    public FavoriteService(IFavoriteRepository favoriteRepository, ICurrentUserService currentUserService)
    {
        _favoriteRepository = favoriteRepository;
        _currentUserService = currentUserService;
    }

    public async Task<Result<IEnumerable<WorkStudyPlace>>> GetMyFavoritesAsync()
    {
        var userId = _currentUserService.UserId;
        if (userId == null) return Result<IEnumerable<WorkStudyPlace>>.Failure("Не авторизован", 401);

        var favorites = await _favoriteRepository.GetUserFavoritesAsync(userId.Value);
        return Result<IEnumerable<WorkStudyPlace>>.Success(favorites.Select(f => f.Place!));
    }

    public async Task<Result> ToggleFavoriteAsync(int placeId)
    {
        var userId = _currentUserService.UserId;
        if (userId == null) return Result.Failure("Не авторизован", 401);

        if (await _favoriteRepository.IsFavoriteAsync(userId.Value, placeId))
        {
            await _favoriteRepository.RemoveAsync(userId.Value, placeId);
            return Result.Success(200); // Removed
        }
        else
        {
            await _favoriteRepository.AddAsync(new Favorite { UserId = userId.Value, PlaceId = placeId });
            return Result.Success(201); // Added
        }
    }

    public async Task<Result<string>> CompareWithAiAsync()
    {
        var userId = _currentUserService.UserId;
        if (userId == null) return Result<string>.Failure("Не авторизован", 401);

        var favorites = await _favoriteRepository.GetUserFavoritesAsync(userId.Value);
        if (!favorites.Any()) return Result<string>.Failure("Список избранного пуст", 400);

        // Базовый расчет оптимального варианта
        var bestChoice = favorites.OrderByDescending(f => 
            f.Place!.PowerOutletsRating + (f.Place.HasWifi ? 1 : 0)
        ).First();

        var aiAnalysis = $"Анализ завершен. Основываясь на рейтинге розеток и наличии Wi-Fi, " +
                         $"лучшим выбором для вас является {bestChoice.Place!.Name}.";

        return Result<string>.Success(aiAnalysis);
    }
}
