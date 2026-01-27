using Claro.Application.Common.Enums;
using Claro.Application.Common.Interfaces;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Http;

namespace AssetsCrm.Application.Commands
{
    public class AttachmentsPostCommand : IRequest<string>
    {
        public IFormFile File { get; set; }

        public FileType FileType { get; set; }

        public class Validator : AbstractValidator<AttachmentsPostCommand>
        {
            public Validator()
            {
                RuleFor(c => c.File).NotNull();

                RuleFor(c => c.FileType).IsInEnum();
            }
        }

        public class Handler(IStorageService service) : IRequestHandler<AttachmentsPostCommand, string>
        {
            public async Task<string> Handle(AttachmentsPostCommand request, CancellationToken cancellationToken)
            {
                var file = await service.SaveAsync(request.FileType.ToString(), request.File);

                return file.saveName;
            }
        }
    }
}
