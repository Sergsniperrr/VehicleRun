using System;
using _Project.Core.Localization;
using _Project.Core.Purchasing;
using _Project.Features.Effects;
using UnityEngine;
using VContainer;

namespace _Project.UI.Windows
{
    public class IapShopWindow : Window
    {
        private const string PaymentKey = "popup.iap.payment";
        private const string PurchasedKey = "popup.iap.purchased";
        private const string FailedKey = "popup.iap.failed";

        [SerializeField] private IapProductCardView[] _cards;
        [SerializeField] private FloatingTextView _message;
        [SerializeField] private float _messageRise;

        private IIapShop _shop;
        private ILocalizationService _localization;

        protected override void Awake()
        {
            base.Awake();
            _message.gameObject.SetActive(false);

            foreach (IapProductCardView card in _cards)
            {
                card.BuyClicked += OnCardBuyClicked;
            }
        }

        protected override void OnDestroy()
        {
            base.OnDestroy();

            foreach (IapProductCardView card in _cards)
            {
                card.BuyClicked -= OnCardBuyClicked;
            }
        }

        [Inject]
        public void Construct(IIapShop shop, ILocalizationService localization)
        {
            _shop = shop ?? throw new ArgumentNullException(nameof(shop));
            _localization = localization ?? throw new ArgumentNullException(nameof(localization));
        }

        public override void Show()
        {
            ShowOffers();
            base.Show();

            _shop.Changed += OnShopChanged;
            _shop.PurchaseFinished += OnPurchaseFinished;
        }

        public override void Hide()
        {
            _shop.Changed -= OnShopChanged;
            _shop.PurchaseFinished -= OnPurchaseFinished;
            base.Hide();
        }

        private void ShowOffers()
        {
            foreach (IapProductCardView card in _cards)
            {
                ShowOffer(card);
            }
        }

        private void ShowOffer(IapProductCardView card)
        {
            if (_shop.IsOwned(card.ProductId))
            {
                card.ShowOwned();

                return;
            }

            if (_shop.PendingProductId == card.ProductId)
            {
                card.ShowPayment(_localization.Get(PaymentKey));

                return;
            }

            card.ShowPrice(_shop.GetPrice(card.ProductId));
        }

        private void ShowMessage(string text, IapProductCardView card)
        {
            Transform messageParent = _message.transform.parent;
            float cardHeight = messageParent.InverseTransformPoint(card.BuyButtonPosition).y;
            _message.Show(text, new Vector3(0f, cardHeight + _messageRise, 0f));
        }

        private IapProductCardView FindCard(string productId)
        {
            foreach (IapProductCardView card in _cards)
            {
                if (card.ProductId == productId)
                {
                    return card;
                }
            }

            return null;
        }

        private void OnCardBuyClicked(IapProductCardView card)
        {
            _shop.Buy(card.ProductId);
        }

        private void OnShopChanged()
        {
            ShowOffers();
        }

        private void OnPurchaseFinished(string productId, IapPurchaseResult result)
        {
            IapProductCardView card = FindCard(productId);

            if (card == null)
            {
                return;
            }

            string key = result == IapPurchaseResult.Purchased ? PurchasedKey : FailedKey;
            ShowMessage(_localization.Get(key), card);
        }
    }
}
