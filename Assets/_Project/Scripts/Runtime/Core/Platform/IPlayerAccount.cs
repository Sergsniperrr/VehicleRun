using System.Threading;
using Cysharp.Threading.Tasks;

namespace _Project.Core.Platform
{
    public interface IPlayerAccount
    {
        bool IsSupported { get; }

        bool IsAuthorized { get; }

        UniTask<bool> AuthorizeAsync(CancellationToken cancellationToken = default);
    }
}
