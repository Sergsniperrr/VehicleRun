using System;

namespace _Project.Core.Purchasing
{
    public interface IIapShop
    {
        string PendingProductId { get; }

        event Action Changed;

        event Action<string, IapPurchaseResult> PurchaseFinished;

        bool IsOwned(string productId);

        bool CanBuy(string productId);

        string GetPrice(string productId);

        bool Buy(string productId);
    }
}
