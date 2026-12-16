using System;
using System.Collections.Generic;
using System.Threading;
using _Project.Core.Leaderboards;
using _Project.Core.Localization;
using _Project.Core.Platform;
using _Project.Features.Economy;
using _Project.Features.Leaderboards;
using Cysharp.Threading.Tasks;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using VContainer;
using VContainer.Unity;

namespace _Project.UI.Windows
{
    public class LeaderboardWindow : Window
    {
        private const string LoadingKey = "popup.leaderboard.loading";
        private const string EmptyKey = "popup.leaderboard.empty";
        private const string AnonymousKey = "popup.leaderboard.anonymous";
        private const string SignInHintKey = "popup.leaderboard.signInHint";

        private readonly List<LeaderboardRowView> _rows = new List<LeaderboardRowView>();

        [SerializeField] private LeaderboardRowView _rowPrefab;
        [SerializeField] private RectTransform _rowsRoot;
        [SerializeField] private TMP_Text _status;
        [SerializeField] private Button _signInButton;

        private ILeaderboardService _leaderboard;
        private IPlayerAccount _playerAccount;
        private LeaderboardScoreSubmitter _submitter;
        private CoinsFormatter _formatter;
        private ILocalizationService _localization;
        private IAvatarLoader _avatarLoader;
        private IObjectResolver _resolver;
        private CancellationTokenSource _loading;

        protected override void Awake()
        {
            base.Awake();
            CollectDesignRows();
            _signInButton.onClick.AddListener(OnSignInClicked);
        }

        protected override void OnDestroy()
        {
            base.OnDestroy();
            _signInButton.onClick.RemoveListener(OnSignInClicked);
            CancelLoading();
        }

        [Inject]
        public void Construct(
            ILeaderboardService leaderboard,
            IPlayerAccount playerAccount,
            LeaderboardScoreSubmitter submitter,
            CoinsFormatter formatter,
            ILocalizationService localization,
            IAvatarLoader avatarLoader,
            IObjectResolver resolver)
        {
            _leaderboard = leaderboard ?? throw new ArgumentNullException(nameof(leaderboard));
            _playerAccount = playerAccount ?? throw new ArgumentNullException(nameof(playerAccount));
            _submitter = submitter ?? throw new ArgumentNullException(nameof(submitter));
            _formatter = formatter ?? throw new ArgumentNullException(nameof(formatter));
            _localization = localization ?? throw new ArgumentNullException(nameof(localization));
            _avatarLoader = avatarLoader ?? throw new ArgumentNullException(nameof(avatarLoader));
            _resolver = resolver ?? throw new ArgumentNullException(nameof(resolver));
        }

        public override void Show()
        {
            base.Show();
            CancelLoading();
            _loading = new CancellationTokenSource();
            ShowContentAsync(_loading.Token).Forget();
        }

        public override void Hide()
        {
            CancelLoading();
            base.Hide();
        }

        private async UniTask ShowContentAsync(CancellationToken cancellationToken)
        {
            if (NeedsAuthorization())
            {
                ShowSignIn();

                return;
            }

            HideSignIn();
            _submitter.Submit();
            await LoadRowsAsync(cancellationToken);
        }

        private async UniTask AuthorizeAsync(CancellationToken cancellationToken)
        {
            _signInButton.interactable = false;
            bool authorized;

            try
            {
                authorized = await _playerAccount.AuthorizeAsync(cancellationToken);
            }
            catch (OperationCanceledException)
            {
                return;
            }

            _signInButton.interactable = true;

            if (authorized == false)
            {
                return;
            }

            HideSignIn();
            _submitter.Submit();
            await LoadRowsAsync(cancellationToken);
        }

        private bool NeedsAuthorization()
        {
            return _playerAccount.IsSupported && _playerAccount.IsAuthorized == false;
        }

        private void ShowSignIn()
        {
            HideRows();
            ShowStatus(SignInHintKey);
            _signInButton.interactable = true;
            _signInButton.gameObject.SetActive(true);
        }

        private void HideSignIn()
        {
            _signInButton.gameObject.SetActive(false);
        }

        private async UniTask LoadRowsAsync(CancellationToken cancellationToken)
        {
            HideRows();
            ShowStatus(LoadingKey);
            LeaderboardTable table;

            try
            {
                table = await _leaderboard.LoadAsync(cancellationToken);
            }
            catch (OperationCanceledException)
            {
                return;
            }

            if (table.Rows.Count == 0)
            {
                ShowStatus(EmptyKey);

                return;
            }

            _status.gameObject.SetActive(false);
            ShowRows(table.Rows, cancellationToken);
        }

        private void ShowRows(IReadOnlyList<LeaderboardRow> rows, CancellationToken cancellationToken)
        {
            CreateMissingRows(rows.Count);

            for (int i = 0; i < rows.Count; i++)
            {
                LeaderboardRow row = rows[i];
                LeaderboardRowView view = _rows[i];
                string score = _formatter.FormatShort(row.Score);
                view.Show(row.Rank, GetPlayerName(row), score, row.IsCurrentPlayer);
                LoadAvatarAsync(view, row.AvatarUrl, cancellationToken).Forget();
            }
        }

        private async UniTaskVoid LoadAvatarAsync(LeaderboardRowView view, string url, CancellationToken cancellationToken)
        {
            if (string.IsNullOrWhiteSpace(url))
            {
                return;
            }

            try
            {
                Sprite avatar = await _avatarLoader.LoadAsync(url, cancellationToken);
                view.SetAvatar(avatar);
            }
            catch (OperationCanceledException)
            {
            }
        }

        private string GetPlayerName(LeaderboardRow row)
        {
            if (string.IsNullOrWhiteSpace(row.PlayerName))
            {
                return _localization.Get(AnonymousKey);
            }

            return row.PlayerName;
        }

        private void CreateMissingRows(int rowCount)
        {
            while (_rows.Count < rowCount)
            {
                LeaderboardRowView row = _resolver.Instantiate(_rowPrefab, _rowsRoot);
                _rows.Add(row);
            }
        }

        private void CollectDesignRows()
        {
            foreach (Transform child in _rowsRoot)
            {
                if (child.TryGetComponent(out LeaderboardRowView row))
                {
                    _rows.Add(row);
                    row.Hide();
                }
            }
        }

        private void HideRows()
        {
            foreach (LeaderboardRowView row in _rows)
            {
                row.Hide();
            }
        }

        private void ShowStatus(string key)
        {
            _status.text = _localization.Get(key);
            _status.gameObject.SetActive(true);
        }

        private void CancelLoading()
        {
            if (_loading == null)
            {
                return;
            }

            _loading.Cancel();
            _loading.Dispose();
            _loading = null;
        }

        private void OnSignInClicked()
        {
            CancelLoading();
            _loading = new CancellationTokenSource();
            AuthorizeAsync(_loading.Token).Forget();
        }
    }
}
