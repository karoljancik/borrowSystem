using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using AssetBorrowingSystem.Application.Interfaces;
using AssetBorrowingSystem.Domain;
using MediatR;

namespace AssetBorrowingSystem.Application.Assets.Queries;

public record AssetDto(Guid Id, string Name, string Description, string Status);

public record GetAllAssetsQuery() : IRequest<IEnumerable<AssetDto>>;

public class GetAllAssetsQueryHandler : IRequestHandler<GetAllAssetsQuery, IEnumerable<AssetDto>>
{
    private readonly IAssetRepository _assetRepository;

    public GetAllAssetsQueryHandler(IAssetRepository assetRepository)
    {
        _assetRepository = assetRepository;
    }

    public async Task<IEnumerable<AssetDto>> Handle(GetAllAssetsQuery request, CancellationToken cancellationToken)
    {
        var assets = await _assetRepository.GetAllAsync(cancellationToken);
        
        return assets.Select(a => new AssetDto(
            a.Id,
            a.Name,
            a.Description,
            a.Status.ToString()
        ));
    }
}
