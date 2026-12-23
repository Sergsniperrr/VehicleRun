using System;
using System.Collections.Generic;
using _Project.Core.Purchasing;
using _Project.Core.Time;
using VContainer.Unity;

namespace _Project.Features.Purchasing
{
    public class SimulatedIapShop : IIapShop, ITickable
    {
        private const float PaymentSeconds = 1.2f;

        private readonly IapCatalogConfig _catalog;
        private readonly ITimeService _time;
        private readonly HashSet<string> _ownedProducts = new HashSet<string>();

        private string _pendingProductId = string.Empty;
        private float _pendingSeconds;

        public SimulatedIapShop(IapCatalogConfig catalog, ITimeService time)
        {
            _catalog = catalog ?? throw new ArgumentNullException(nameof(catalog));
            _time = time ?? throw new ArgumentNullException(nameof(time));
        }

        public event Action Changed;

        public event Action<string, IapPurchaseResult> PurchaseFinished;

        public string PendingProductId => _pendingProductId;

        public bool IsOwned(string productId)
        {
            return _ownedProducts.Contains(GetProduct(productId).Id);
        }

        public bool CanBuy(string productId)
        {
            IapProductDefinition product = GetProduct(productId);

            if (_pendingProductId.Length > 0)
            {
                return false;
            }

            return product.Kind == IapProductKind.Consumable || _ownedProducts.Contains(product.Id) == false;
        }

        public string GetPrice(string productId)
        {
            return GetProduct(productId).SimulatedPrice;
        }

        public bool Buy(string productId)
        {
            if (CanBuy(productId) == false)
            {
                return false;
            }

            _pendingProductId = GetProduct(productId).Id;
            _pendingSeconds = 0f;
            Changed?.Invoke();

            return true;
        }

        public void Tick()
        {
            if (_pendingProductId.Length == 0)
            {
                return;
            }

            _pendingSeconds += _time.DeltaTime;

            if (_pendingSeconds < PaymentSeconds)
            {
                return;
            }

            CompletePayment();
        }

        private void CompletePayment()
        {
            string productId = _pendingProductId;
            _pendingProductId = string.Empty;
            _pendingSeconds = 0f;

            if (GetProduct(productId).Kind == IapProductKind.OneTime)
            {
                _ownedProducts.Add(productId);
            }

            Changed?.Invoke();
            PurchaseFinished?.Invoke(productId, IapPurchaseResult.Purchased);
        }

        private IapProductDefinition GetProduct(string productId)
        {
            if (_catalog.TryGetById(productId, out IapProductDefinition product) == false)
            {
                throw new ArgumentOutOfRangeException(nameof(productId));
            }

            return product;
        }
    }
}
