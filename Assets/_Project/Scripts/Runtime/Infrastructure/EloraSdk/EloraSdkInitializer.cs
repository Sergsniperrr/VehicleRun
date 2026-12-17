using System.Threading;
using _Project.Core.Platform;
using Cysharp.Threading.Tasks;
using Elora.SDK;

namespace _Project.Infrastructure.EloraSdk
{
    public class EloraSdkInitializer : IPlatformInitializer
    {
        private UniTaskCompletionSource _initialization;

        public UniTask InitializeAsync(CancellationToken cancellationToken = default)
        {
            if (_initialization == null)
            {
                _initialization = new UniTaskCompletionSource();
                CreateSdk();
            }

            return _initialization.Task.AttachExternalCancellation(cancellationToken);
        }

        private void CreateSdk()
        {
            if (EloraSDK.IsCreated == false)
            {
                EloraSDK.Create();
            }

            EloraSDK.WhenReady(OnSdkReady);
        }

        private void OnSdkReady()
        {
            _initialization.TrySetResult();
        }
    }
}
