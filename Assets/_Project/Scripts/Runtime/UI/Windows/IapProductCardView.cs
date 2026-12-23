using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace _Project.UI.Windows
{
    public class IapProductCardView : MonoBehaviour
    {
        [SerializeField] private string _productId;
        [SerializeField] private Button _buyButton;
        [SerializeField] private TMP_Text _price;
        [SerializeField] private GameObject _ownedMark;

        public event Action<IapProductCardView> BuyClicked;

        public string ProductId => _productId;

        public Vector3 BuyButtonPosition => _buyButton.transform.position;

        private void Awake()
        {
            if (_productId.Length == 0)
            {
                throw new InvalidOperationException(nameof(_productId));
            }

            _buyButton.onClick.AddListener(OnBuyButtonClicked);
        }

        private void OnDestroy()
        {
            _buyButton.onClick.RemoveListener(OnBuyButtonClicked);
        }

        public void ShowPrice(string price)
        {
            _price.text = price;
            _buyButton.gameObject.SetActive(true);
            _buyButton.interactable = true;
            _ownedMark.SetActive(false);
        }

        public void ShowPayment(string label)
        {
            _price.text = label;
            _buyButton.gameObject.SetActive(true);
            _buyButton.interactable = false;
            _ownedMark.SetActive(false);
        }

        public void ShowOwned()
        {
            _ownedMark.SetActive(true);
            _buyButton.gameObject.SetActive(false);
        }

        private void OnBuyButtonClicked()
        {
            BuyClicked?.Invoke(this);
        }
    }
}
