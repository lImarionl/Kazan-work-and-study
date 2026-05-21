using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using KazanWork.Api.Services;

namespace KazanWork.Api.Controllers;

[Authorize]
[ApiController]
[Route("api/[controller]")]
public class PlaceController : BaseController
{
    private readonly IPlaceService _placeService;

    public PlaceController(IPlaceService placeService)
    {
        _placeService = placeService;
    }

    [HttpGet("list")]
    public async Task<IActionResult> GetPlaces()
    {
        return HandleResult(await _placeService.GetPlacesAsync());
    }
}
