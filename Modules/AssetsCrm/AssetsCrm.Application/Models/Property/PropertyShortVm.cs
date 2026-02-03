using System;
using System.Collections.Generic;
using System.Text;
using Claro.Application.Common.Models;

namespace PropertyCrm.Application.Models.Property
{
    public class PropertyShortVm
    {
        public Guid Id { get; set; }

        public string Code { get; set; }

        public static PropertyShortVm Create(Domain.Entities.Property property)
        {
            return new()
            {
                Id = property.Id,
                Code = property.Code
            };
        }
    }
}
