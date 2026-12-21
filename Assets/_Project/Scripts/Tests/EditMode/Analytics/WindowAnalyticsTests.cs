using _Project.Features.Analytics;
using _Project.Tests.EditMode.Configs;
using _Project.Tests.EditMode.Save;
using _Project.Tests.EditMode.Windows;
using _Project.UI.Windows;
using NUnit.Framework;

namespace _Project.Tests.EditMode.Analytics
{
    public class WindowAnalyticsTests
    {
        private GameConfigFixture _fixture;
        private SaveTestGame _game;
        private WindowQueue _queue;
        private RecordingAnalytics _analytics;
        private WindowAnalytics _reporter;

        [SetUp]
        public void SetUp()
        {
            _fixture = new GameConfigFixture();
            _game = new SaveTestGame(_fixture);
            _queue = new WindowQueue();
            _analytics = new RecordingAnalytics();
            _reporter = new WindowAnalytics(_queue, _analytics, new PlayerSnapshots(_game.Progress, _game.Level, _game.Wallet, _game.TimeService));
            _reporter.Start();
        }

        [TearDown]
        public void TearDown()
        {
            _reporter.Dispose();
            _game.Dispose();
            _fixture.Dispose();
        }

        [Test]
        public void OpenedWindowIsReportedByName()
        {
            FakeWindow catalog = new FakeWindow(true);

            _queue.Open(catalog);

            Assert.That(_analytics.Names.Count, Is.EqualTo(1));
            Assert.That(_analytics.GetData("window_opened")["window"], Is.EqualTo("fake"));
        }

        [Test]
        public void ClosedWindowIsNotReported()
        {
            FakeWindow catalog = new FakeWindow(true);

            _queue.Open(catalog);
            _queue.Close(catalog);

            Assert.That(_analytics.Names.Count, Is.EqualTo(1));
        }
    }
}
