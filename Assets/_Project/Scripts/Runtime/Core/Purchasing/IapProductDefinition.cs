using System;
using UnityEngine;

namespace _Project.Core.Purchasing
{
    [Serializable]
    public class IapProductDefinition
    {
        [SerializeField] private string _id;
        [SerializeField] private IapProductKind _kind;
        [SerializeField] private string _simulatedPrice;

        public string Id => _id;
        public IapProductKind Kind => _kind;
        public string SimulatedPrice => _simulatedPrice;
    }
}
