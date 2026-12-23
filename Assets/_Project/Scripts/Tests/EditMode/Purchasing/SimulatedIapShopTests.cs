using System;
using System.Collections.Generic;
using _Project.Core.Purchasing;
using _Project.Features.Purchasing;
using _Project.Tests.EditMode.Save;
using NUnit.Framework;

namespace _Project.Tests.EditMode.Purchasing
{
    public class SimulatedIapShopTests
    {
        private const float PaymentSeconds = 1.2f;
        private const string UnknownId = "unknown_product";

        private IapCatalogFixture _fixture;
        private FakeTimeService _time;
        private SimulatedIapShop _shop;

        [SetUp]
        public void SetUp()
        {
            _fixture = new IapCatalogFixture();
            _time = new FakeTimeService();
            _shop = new SimulatedIapShop(_fixture.Catalog, _time);
        }

        [TearDown]
        public void TearDown()
        {
            _fixture.Dispose();
        }

        [Test]
        public void ProductIsNotOwnedBeforePurchase()
        {
            Assert.That(_shop.IsOwned(IapCatalogFixture.OneTimeId), Is.False);
            Assert.That(_shop.CanBuy(IapCatalogFixture.OneTimeId), Is.True);
        }

        [Test]
        public void PriceComesFromCatalog()
        {
            Assert.That(_shop.GetPrice(IapCatalogFixture.OneTimeId), Is.EqualTo(IapCatalogFixture.OneTimePrice));
            Assert.That(_shop.GetPrice(IapCatalogFixture.ConsumableId), Is.EqualTo(IapCatalogFixture.ConsumablePrice));
        }

        [Test]
        public void UnknownProductIsRejected()
        {
            Assert.Throws<ArgumentOutOfRangeException>(() => _shop.Buy(UnknownId));
        }

        [Test]
        public void PaymentKeepsProductPendingUntilDelayPasses()
        {
            _shop.Buy(IapCatalogFixture.OneTimeId);
            Advance(PaymentSeconds / 2f);

            Assert.That(_shop.PendingProductId, Is.EqualTo(IapCatalogFixture.OneTimeId));
            Assert.That(_shop.IsOwned(IapCatalogFixture.OneTimeId), Is.False);
        }

        [Test]
        public void OneTimeProductIsOwnedAfterPayment()
        {
            _shop.Buy(IapCatalogFixture.OneTimeId);
            Advance(PaymentSeconds);

            Assert.That(_shop.PendingProductId, Is.Empty);
            Assert.That(_shop.IsOwned(IapCatalogFixture.OneTimeId), Is.True);
            Assert.That(_shop.CanBuy(IapCatalogFixture.OneTimeId), Is.False);
        }

        [Test]
        public void ConsumableProductStaysForSaleAfterPayment()
        {
            _shop.Buy(IapCatalogFixture.ConsumableId);
            Advance(PaymentSeconds);

            Assert.That(_shop.IsOwned(IapCatalogFixture.ConsumableId), Is.False);
            Assert.That(_shop.CanBuy(IapCatalogFixture.ConsumableId), Is.True);
        }

        [Test]
        public void SecondPaymentDoesNotStartWhileFirstIsRunning()
        {
            _shop.Buy(IapCatalogFixture.OneTimeId);

            bool started = _shop.Buy(IapCatalogFixture.ConsumableId);

            Assert.That(started, Is.False);
            Assert.That(_shop.PendingProductId, Is.EqualTo(IapCatalogFixture.OneTimeId));
        }

        [Test]
        public void FinishedPaymentReportsPurchasedProduct()
        {
            List<string> finished = new List<string>();
            IapPurchaseResult result = IapPurchaseResult.Failed;
            _shop.PurchaseFinished += (productId, purchaseResult) =>
            {
                finished.Add(productId);
                result = purchaseResult;
            };

            _shop.Buy(IapCatalogFixture.OneTimeId);
            Advance(PaymentSeconds);

            Assert.That(finished, Is.EqualTo(new[] { IapCatalogFixture.OneTimeId }));
            Assert.That(result, Is.EqualTo(IapPurchaseResult.Purchased));
        }

        [Test]
        public void ChangedIsRaisedOnPaymentStartAndEnd()
        {
            int changes = 0;
            _shop.Changed += () => changes++;

            _shop.Buy(IapCatalogFixture.OneTimeId);
            Advance(PaymentSeconds);

            Assert.That(changes, Is.EqualTo(2));
        }

        [Test]
        public void IdleShopDoesNotReportPurchases()
        {
            int changes = 0;
            _shop.Changed += () => changes++;

            Advance(PaymentSeconds * 2f);

            Assert.That(changes, Is.EqualTo(0));
            Assert.That(_shop.PendingProductId, Is.Empty);
        }

        [Test]
        public void OwnedProductIsNotBoughtAgain()
        {
            _shop.Buy(IapCatalogFixture.OneTimeId);
            Advance(PaymentSeconds);

            bool started = _shop.Buy(IapCatalogFixture.OneTimeId);

            Assert.That(started, Is.False);
            Assert.That(_shop.PendingProductId, Is.Empty);
        }

        private void Advance(float seconds)
        {
            _time.DeltaTime = seconds;
            _shop.Tick();
        }
    }
}
