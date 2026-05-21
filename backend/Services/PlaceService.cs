using KazanWork.Api.Repositories.Tables;
using KazanWork.Api.Repositories;
using KazanWork.Api.Common;

namespace KazanWork.Api.Services;

public interface IPlaceService
{
    Task<Result<IEnumerable<WorkStudyPlace>>> GetPlacesAsync();
}

public class PlaceService : IPlaceService
{
    private readonly IPlaceRepository _repository;

    public PlaceService(IPlaceRepository repository)
    {
        _repository = repository;
    }

    public async Task<Result<IEnumerable<WorkStudyPlace>>> GetPlacesAsync()
    {
        var data = await _repository.GetAllPlacesAsync();
        return Result<IEnumerable<WorkStudyPlace>>.Success(data);
    }
}
