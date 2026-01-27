using System.ComponentModel.DataAnnotations;
using AssetsCrm.Domain.Enums;
using AssetsCrm.Domain.JsonObjects;
using Claro.Domain.Models;
using Claro.Domain.ValueObjects;

namespace AssetsCrm.Domain.Entities
{
    public class AssetProject : AuditableEntity<Guid>
    {
        public LocalizedString Name { get; set; }

        public string Requirements { get; set; }

        public string Notes { get; set; }

        public string RequestSource { get; set; }

        public string QuotationWordLink { get; set; }

        public string OrderCode { get; set; }

        public decimal? FinalPrice { get; set; }

        public decimal? DownPayment { get; set; }

        public DateTimeOffset? DownPaymentDate { get; set; }

        public DateTimeOffset? EstimatedDeadline { get; set; }

        public DateTimeOffset? FinalPaymentDate { get; set; }

        public Company Company { get; set; }
        public Guid CompanyId { get; set; }

        public List<JsonTag> Tags { get; set; }

        public List<Asset> Assets { get; set; } // ToDo Remove after migration to OrderAssets

        public List<OrderStatus> Status { get; set; }

        public List<OrderAssets> OrderAssets { get; set; }

    }
}
