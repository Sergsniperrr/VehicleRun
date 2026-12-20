using System;
using _Project.Features.Offline;
using UnityEngine;
using VContainer;

namespace _Project.UI.Windows
{
    public class OfflineNotice : MonoBehaviour
    {
        [SerializeField] private OfflineWindow _offlineWindow;

        private OfflineIncome _offline;
        private bool _isShowing;

        private void Update()
        {
            if (_offline.HasPendingReward == false)
            {
                _isShowing = false;

                return;
            }

            if (_isShowing)
            {
                return;
            }

            _isShowing = true;
            _offlineWindow.ShowPendingReward();
        }

        [Inject]
        public void Construct(OfflineIncome offline)
        {
            _offline = offline ?? throw new ArgumentNullException(nameof(offline));
        }
    }
}
