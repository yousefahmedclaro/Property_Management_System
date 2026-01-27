using Claro.Application.Common.Enums;
using Claro.Application.Common.Exceptions;
using Claro.Application.Common.Interfaces;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;

namespace Identity.Application.Commands
{
    public class UserPutPhotoCommand : IRequest
    {
        public string Email { get; set; }
        public IFormFile Photo { get; set; }

        public class Validator : AbstractValidator<UserPutPhotoCommand>
        {
            public Validator() => RuleFor(c => c.Photo).NotNull();
        }

        public class Handler(IIdentityDbContext context, IStorageService storageService)
            : IRequestHandler<UserPutPhotoCommand>
        {
            public async Task Handle(UserPutPhotoCommand request, CancellationToken ct)
            {
                var user = await context.Users
                    .FirstOrDefaultAsync(c => c.Email == request.Email, ct);

                if (user is null)
                {
                    throw new NotFoundException();
                }

                if (request.Photo is not null)
                {
                    var photoUrl = await storageService.SaveAsync(FileType.Picture.ToString(), request.Photo);
                    user.PictureUri = photoUrl.saveName;
                }

                await context.SaveChangesAsync(ct);
            }
        }
    }
}
