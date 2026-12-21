using System;
using _Project.Core.Analytics;
using _Project.Core.Analytics.Events;
using _Project.Features.Analytics;
using VContainer.Unity;

namespace _Project.UI.Windows
{
    public class WindowAnalytics : IStartable, IDisposable
    {
        private const string WindowSuffix = "Window";

        private readonly WindowQueue _windows;
        private readonly IAnalyticsService _analytics;
        private readonly PlayerSnapshots _snapshots;

        private IWindow _reported;

        public WindowAnalytics(WindowQueue windows, IAnalyticsService analytics, PlayerSnapshots snapshots)
        {
            _windows = windows ?? throw new ArgumentNullException(nameof(windows));
            _analytics = analytics ?? throw new ArgumentNullException(nameof(analytics));
            _snapshots = snapshots ?? throw new ArgumentNullException(nameof(snapshots));
        }

        public void Start()
        {
            _windows.CurrentChanged += OnCurrentChanged;
        }

        public void Dispose()
        {
            _windows.CurrentChanged -= OnCurrentChanged;
        }

        private string DescribeWindow(IWindow window)
        {
            string name = window.GetType().Name;

            if (name.EndsWith(WindowSuffix, StringComparison.Ordinal) && name.Length > WindowSuffix.Length)
            {
                name = name.Substring(0, name.Length - WindowSuffix.Length);
            }

            return name.ToLowerInvariant();
        }

        private void OnCurrentChanged()
        {
            IWindow current = _windows.Current;

            if (current == null || ReferenceEquals(current, _reported))
            {
                _reported = current;

                return;
            }

            _reported = current;
            _analytics.ReportEvent(new WindowOpenedEvent(_snapshots.Take(), DescribeWindow(current)));
        }
    }
}
