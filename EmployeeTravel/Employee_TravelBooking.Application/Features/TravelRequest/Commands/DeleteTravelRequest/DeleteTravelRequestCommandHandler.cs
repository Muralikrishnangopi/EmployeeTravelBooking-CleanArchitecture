using Employee_TravelBooking.Application.Contracts.Persistence;
using Employee_TravelBooking.Application.Exceptions;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Employee_TravelBooking.Application.Features.TravelRequest.Commands.DeleteTravelRequest
{
    public class DeleteTravelRequestCommandHandler : IRequestHandler<DeleteTravelRequestCommand, Unit>
    {
        private readonly ITravelRequestRepository travelRequestRepository;

        public DeleteTravelRequestCommandHandler(ITravelRequestRepository travelRequestRepository)
        {
            this.travelRequestRepository = travelRequestRepository;
        }
        public async Task<Unit> Handle(DeleteTravelRequestCommand request, CancellationToken cancellationToken)
        {
            var TravelToRemove=await travelRequestRepository.GetByIdAsync(request.Id);
            if(TravelToRemove==null)
            {
                throw new NotFoundException(nameof(TravelRequest), request.Id);
            }
            await travelRequestRepository.DeleteAsync(TravelToRemove);
            return Unit.Value;
        }
    }
}
