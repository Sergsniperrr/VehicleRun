using System;
using _Project.Core.Save;
using Elora.SDK;

namespace _Project.Infrastructure.EloraSdk
{
    public class EloraSettingsStorage : ISettingsStorage
    {
        private const string SettingsKey = "settings.audio";

        public bool TryRead(out SettingsSave settings)
        {
            settings = EloraSDK.Data.GetObject<SettingsSave>(SettingsKey);

            return settings != null;
        }

        public void Write(SettingsSave settings)
        {
            if (settings == null)
            {
                throw new ArgumentNullException(nameof(settings));
            }

            EloraSDK.Data.SetObject(SettingsKey, settings, false);
        }
    }
}
