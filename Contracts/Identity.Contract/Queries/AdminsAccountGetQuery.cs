using Identity.Contract.Models;
using MediatR;

namespace Identity.Contract.Queries;

public class AdminsAccountGetQuery : IRequest<List<AdminAccountDto>>, IRequest
{

}
