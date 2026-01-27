using AssetsCrm.Domain.Entities;
using Claro.Domain.ValueObjects;

namespace AssetsCrm.Application.Models.OrderAsset
{
    public class OrderAssetVm
    {
        public Guid Id { get; set; }

        public string Code { get; set; }

        public LocalizedString Name { get; set; }

        public string Company { get; set; }

        public string Status { get; set; }

        public List<string> Assets { get; set; }

        public string notes  { get; set; }

        public string requestSource { get; set; }

        public string QuotationWordLink { get; set; }

        public string Requirements { get; set; }


        public static OrderAssetVm Create(OrderAssets orderAssets)
        {
            return new OrderAssetVm
            {
                Id = orderAssets.Id,
                Code = orderAssets.AssetProject.OrderCode,
                Name = orderAssets.AssetProject.Name,
                Status = GetCurrentOrderStatus(orderAssets.AssetProject),
                Assets = orderAssets.Asset != null ? new List<string> { orderAssets.Asset.Name } : new List<string>(),
                Company = orderAssets.Asset.Company?.Name ?? "unknown",
                Requirements = orderAssets.AssetProject.Requirements,
                notes = orderAssets.AssetProject.Notes,
                QuotationWordLink = orderAssets.AssetProject.QuotationWordLink,
                requestSource = orderAssets.AssetProject.RequestSource,
            };
        }

        private static string GetCurrentOrderStatus(AssetProject assetProject)
        {
            var latestStatus = assetProject?.Status?
                .OrderByDescending(s => s.Date)
                .FirstOrDefault();

            if (latestStatus == null)
                return "Unknown";

            return GetOrderStatusName(latestStatus.Status);
        }

        private static string GetOrderStatusName(Domain.Enums.Status statusEnum)
        {
            return statusEnum switch
            {
                Domain.Enums.Status.NewOrder => "New Order",
                Domain.Enums.Status.Approved => "Approved",
                Domain.Enums.Status.InProgress => "In Progress",
                Domain.Enums.Status.Delivered => "Delivered",
                Domain.Enums.Status.Canceled => "Canceled",
                Domain.Enums.Status.Closed => "Closed",
                _ => statusEnum.ToString()
            };
        }
    }
}
