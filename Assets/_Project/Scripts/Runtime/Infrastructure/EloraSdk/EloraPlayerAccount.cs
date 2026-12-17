using System.Threading;
using _Project.Core.Platform;
using Cysharp.Threading.Tasks;
using Elora.SDK;

namespace _Project.Infrastructure.EloraSdk
{
    public class EloraPlayerAccount : IPlayerAccount
    {
        public bool IsSupported => EloraSDK.Player.IsSupported;

        public bool IsAuthorized => EloraSDK.Player.IsAuthorized;

        public UniTask<bool> AuthorizeAsync(CancellationToken cancellationToken = default)
        {
            UniTaskCompletionSource<bool> completion = new UniTaskCompletionSource<bool>();
            EloraSDK.Player.Authorize(authorized => completion.TrySetResult(authorized));

            return completion.Task.AttachExternalCancellation(cancellationToken);
        }
    }
}
