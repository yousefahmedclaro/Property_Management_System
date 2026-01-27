using AssetsCrm.Domain.Enums;
using Claro.Application.Common.Models;

namespace AssetsCrm.Application.Commands.Tags
{
    public class TagsPostPutCommand
    {
        public LocalizedStringDto Name { get; set; }

        public Category Category { get; set; }
    }
}
