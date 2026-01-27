using AssetsCrm.Contract.Models;
using MediatR;

namespace AssetsCrm.Contract.Queries
{
    public class CompaniesContractGetQuery : IRequest<List<CompanyContract>>
    {
        public List<Guid> CompaniesIds { get; set; }
    }
}
