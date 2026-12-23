using System;
using UnityEngine;

namespace _Project.Core.Purchasing
{
    [CreateAssetMenu(fileName = "IapCatalogConfig", menuName = "_Project/Game/Iap Catalog Config", order = 8)]
    public class IapCatalogConfig : ScriptableObject
    {
        [SerializeField] private IapProductDefinition[] _products = Array.Empty<IapProductDefinition>();

        public int Count => _products.Length;

        public IapProductDefinition GetAt(int index)
        {
            return _products[index];
        }

        public bool TryGetById(string id, out IapProductDefinition definition)
        {
            foreach (IapProductDefinition product in _products)
            {
                if (product.Id == id)
                {
                    definition = product;

                    return true;
                }
            }

            definition = null;

            return false;
        }
    }
}
