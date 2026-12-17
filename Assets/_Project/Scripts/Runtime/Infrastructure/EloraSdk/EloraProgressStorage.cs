using System;
using _Project.Core.Save;
using Elora.SDK;

namespace _Project.Infrastructure.EloraSdk
{
    public class EloraProgressStorage : IProgressStorage
    {
        private const string StateKey = "progress.state";
        private const string BackupKey = "progress.backup";

        private bool _isStateReadFromFailedLoad;

        public bool TryReadState(out GameSave save)
        {
            _isStateReadFromFailedLoad = EloraSDK.Data.LoadState == DataState.Failed;

            return TryRead(StateKey, out save);
        }

        public bool TryReadBackup(out GameSave save)
        {
            return TryRead(BackupKey, out save);
        }

        public void WriteState(GameSave save, bool isImportant)
        {
            Write(StateKey, save, isImportant);
        }

        public void WriteBackup(GameSave save)
        {
            Write(BackupKey, save, true);
        }

        private bool TryRead(string key, out GameSave save)
        {
            save = EloraSDK.Data.GetObject<GameSave>(key);

            return save != null;
        }

        private void Write(string key, GameSave save, bool isImportant)
        {
            if (save == null)
            {
                throw new ArgumentNullException(nameof(save));
            }

            if (_isStateReadFromFailedLoad)
            {
                return;
            }

            EloraSDK.Data.SetObject(key, save, isImportant);
        }
    }
}
