using System;
using System.Collections.Generic;
using System.Text;
using Claro.Application.Common.Models;
using PropertyCrm.Domain.Entities;

namespace PropertyCrm.Application.Models.Category
{
    public class CategoryShortVm
    {
        public Guid Id { get; set; }

        public string Name { get; set; }

        public static CategoryShortVm Create(PropertyCrm.Domain.Entities.Category category)
        {
            return new()
            {
                Id = category.Id,
                Name = category.Name,
            };
        }
    }
}
