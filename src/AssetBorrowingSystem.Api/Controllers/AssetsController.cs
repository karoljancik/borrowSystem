using AssetBorrowingSystem.Application.Assets.Commands;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace AssetBorrowingSystem.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AssetsController : ControllerBase
{
    private readonly IMediator _mediator;

    public AssetsController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpPost]
    public async Task<IActionResult> CreateAsset([FromBody] CreateAssetCommand command)
    {
        var assetId = await _mediator.Send(command);
        return CreatedAtAction(nameof(CreateAsset), new { id = assetId }, new { Id = assetId });
    }

    [HttpGet]
    public async Task<IActionResult> GetAllAssets()
    {
        var assets = await _mediator.Send(new AssetBorrowingSystem.Application.Assets.Queries.GetAllAssetsQuery());
        return Ok(assets);
    }
}
