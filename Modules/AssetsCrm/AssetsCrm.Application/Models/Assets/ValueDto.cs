using AssetsCrm.Domain.JsonObjects;
using Claro.Application.Common.Enums;
using Claro.Application.Common.Interfaces;

namespace AssetsCrm.Application.Models.Assets
{
    public class ValueDto
    {
        public Guid Id { get; set; }

        public DateTimeOffset EvaluatedAt { get; set; }

        public string EvaluatedBy { get; set; }

        public double Value { get; set; }

        public string ReportUrl { get; set; }

        public bool IsFinal { get; set; }
        public bool IsCurrent { get; set; }

        public bool Detailed { get; set; }

        public bool IsRental { get; set; }

        public static ValueDto Create(Value value, IStorageLocationService locationService) => new()
        {
            Id = value.Id,
            EvaluatedAt = value.EvaluatedAt,
            EvaluatedBy = value.EvaluatedBy,
            Value = value.Price,
            IsCurrent = value.IsCurrent,
            Detailed = value.Detailed,
            IsFinal = value.IsFinal,
            IsRental = value.IsRental,
            ReportUrl = string.IsNullOrEmpty(value.Report)
                ? string.Empty
                : locationService.GetUrl(FileType.Document.ToString(), value.Report)
        };
    }
}
