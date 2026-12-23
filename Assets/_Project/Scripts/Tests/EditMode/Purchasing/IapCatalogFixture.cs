using System;
using System.Collections.Generic;
using _Project.Core.Purchasing;
using UnityEditor;
using UnityEngine;
using Object = UnityEngine.Object;

namespace _Project.Tests.EditMode.Purchasing
{
    public class IapCatalogFixture : IDisposable
    {
        public const string OneTimeId = "no_ads";
        public const string ConsumableId = "coins_small";
        public const string OneTimePrice = "299 руб.";
        public const string ConsumablePrice = "99 руб.";

        private readonly List<Object> _createdObjects = new List<Object>();

        public IapCatalogFixture()
        {
            Catalog = Create<IapCatalogConfig>();
            FillCatalog();
        }

        public IapCatalogConfig Catalog { get; }

        public void Dispose()
        {
            foreach (Object createdObject in _createdObjects)
            {
                Object.DestroyImmediate(createdObject);
            }

            _createdObjects.Clear();
        }

        private T Create<T>() where T : ScriptableObject
        {
            T instance = ScriptableObject.CreateInstance<T>();
            _createdObjects.Add(instance);

            return instance;
        }

        private void FillCatalog()
        {
            SerializedObject serializedObject = new SerializedObject(Catalog);
            SerializedProperty products = serializedObject.FindProperty("_products");
            products.arraySize = 2;
            FillProduct(products.GetArrayElementAtIndex(0), OneTimeId, IapProductKind.OneTime, OneTimePrice);
            FillProduct(products.GetArrayElementAtIndex(1), ConsumableId, IapProductKind.Consumable, ConsumablePrice);
            serializedObject.ApplyModifiedPropertiesWithoutUndo();
        }

        private void FillProduct(SerializedProperty product, string id, IapProductKind kind, string price)
        {
            product.FindPropertyRelative("_id").stringValue = id;
            product.FindPropertyRelative("_kind").enumValueIndex = (int)kind;
            product.FindPropertyRelative("_simulatedPrice").stringValue = price;
        }
    }
}
