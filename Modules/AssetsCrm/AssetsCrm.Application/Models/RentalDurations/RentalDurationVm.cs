using System;
using System.Collections.Generic;
using System.Text;
using Claro.Application.Common.Models;
using PropertyCrm.Domain.Entities;

namespace PropertyCrm.Application.Models.RentalDurations
{
    public class RentalDurationVm
    {
        public Guid Id { get; set; }

        public string Name { get; set; }

        public int Months { get; set; }

        public static RentalDurationVm Create(RentalDuration rentalDuration)
        {
            return new()
            {
                Id = rentalDuration.Id,
                Name = rentalDuration.Name,
                Months = rentalDuration.Months,
            };
        }
    }
}
