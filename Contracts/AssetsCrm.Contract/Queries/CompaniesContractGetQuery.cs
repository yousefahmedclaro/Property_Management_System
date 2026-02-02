using PropertyCrm.Contract.Models;
using MediatR;

namespace PropertyCrm.Contract.Queries
{
    public class CompaniesContractGetQuery : IRequest<List<CompanyContract>>
    {
        public List<Guid> CompaniesIds { get; set; }
    }
}
