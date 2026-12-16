using System.Threading;
using _Project.Core.Platform;
using Cysharp.Threading.Tasks;
using JTLStudio.SDK;

namespace _Project.Infrastructure.JTL
{
    public class JTLPlayerAccount : IPlayerAccount
    {
        public bool IsSupported => JTLSDK.Player.IsSupported;

        public bool IsAuthorized => JTLSDK.Player.IsAuthorized;

        public UniTask<bool> AuthorizeAsync(CancellationToken cancellationToken = default)
        {
            UniTaskCompletionSource<bool> completion = new UniTaskCompletionSource<bool>();
            JTLSDK.Player.Authorize(authorized => completion.TrySetResult(authorized));

            return completion.Task.AttachExternalCancellation(cancellationToken);
        }
    }
}
