using Identity.Contract.Models;
using MediatR;

namespace Identity.Contract.Queries
{
    public class AccountContractGetBasicDataQuery : IRequest<AccountBasicVm>
    {
        public string AccountId { get; set; }
    }
}
