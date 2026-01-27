using AssetsCrm.Domain.Entities;
using Claro.Application.Common.Extensions;
using Claro.Application.Common.Models;
using Claro.Domain.ValueObjects;

namespace AssetsCrm.Application.Models.Studies
{
    public class StudyDTO
    {
        public Guid Id { get; set; }

        public required LocalizedStringDto Name { get; set; }

        public string EvaluatedBy { get; set; }

        public DateTimeOffset EvaluatedAt { get; set; }

        public decimal? MarketValue { get; set; }

        public decimal? RentalValue { get; set; }

        public string FinalReport { get; set; }
        public string StudyExcelUrl { get; set; }
        public string StudyWordUrl { get; set; }

        public string Asset { get; set; }
        public Guid AssetId { get; set; }

        public static StudyDTO MapToStudyDTO(Study study)
        {
            return new StudyDTO
            {
                Id = study.Id,
                Name = study.Name.ProjectTo<LocalizedStringDto, LocalizedString>(),
                EvaluatedBy = study.EvaluatedBy,
                EvaluatedAt = study.EvaluatedAt,
                MarketValue = study.MarketValue,
                RentalValue = study.RentalValue,
                StudyExcelUrl = study.StudyExcelUrl,
                StudyWordUrl = study.StudyWordUrl,
                FinalReport = study.FinalReport,
                Asset = study.Asset.Name,
                AssetId = study.AssetId
            };
        }
    }
}
