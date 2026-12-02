using Krzaq.MediatR.Interfaces;
using KrzaqRPG.Backend.WebApi.Core.Errors;
using KrzaqRPG.Backend.WebApi.Core.Exceptions;
using KrzaqRPG.Backend.WebApi.Services;

namespace KrzaqRPG.Backend.WebApi.CQRS.Commands.Travel.Cancel;

public class CancelTravelCommandHandler(ITravelService travelService)
    : IRequestHandler<CancelTravelCommand>
{
    public async ValueTask Handle(
        CancelTravelCommand request,
        CancellationToken cancellationToken = default)
    {
        if (!await travelService.CancelTravelAsync(request.TravelId, cancellationToken))
            throw new ConflictException(ErrorCode.TravelNotActive);
    }
}
