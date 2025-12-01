using AutoMapper;
using Employee_TravelBooking.Application.Contracts.Persistence;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Employee_TravelBooking.Application.Features.TravelRequest.Commands.UpdateTravelRequest
{
    public class UpdateTravelRequestCommandHandler : IRequestHandler<UpdateTravelRequestCommand, int>
    {
        private readonly IMapper mapper;
        private readonly ITravelRequestRepository travelRequestRepository;

        public UpdateTravelRequestCommandHandler(IMapper mapper,ITravelRequestRepository travelRequestRepository)
        {
            this.mapper = mapper;
            this.travelRequestRepository = travelRequestRepository;
        }
        public async Task<int> Handle(UpdateTravelRequestCommand request, CancellationToken cancellationToken)
        {
            var travelToUpdate=await travelRequestRepository.GetByIdAsync(request.TravelId);
            if (travelToUpdate != null)
            {
                travelToUpdate.Comments = request.Comments;
                travelToUpdate.Status=request.status;
                travelToUpdate.ApprovedDate= DateOnly.FromDateTime(DateTime.Now);
                await travelRequestRepository.UpdateAsync(travelToUpdate);
                return travelToUpdate.Id;
            }
            return 0;
        }
    }
}
