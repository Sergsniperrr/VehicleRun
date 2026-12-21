using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using _Project.Core.Analytics;
using Io.AppMetrica;
using VContainer.Unity;

namespace _Project.Infrastructure.Analytics
{
    public class AppMetricaTracker : IAnalyticsTracker, IStartable
    {
        private const string ApiKey = "31501704-1b6a-42fc-aad8-7143358cec25";

        public void Start()
        {
            AppMetrica.Activate(new AppMetricaConfig(ApiKey));
        }

        public void Track(string eventName)
        {
            if (string.IsNullOrEmpty(eventName))
            {
                throw new ArgumentNullException(nameof(eventName));
            }

            AppMetrica.ReportEvent(eventName);
        }

        public void Track(string eventName, Dictionary<string, string> eventData)
        {
            if (string.IsNullOrEmpty(eventName))
            {
                throw new ArgumentNullException(nameof(eventName));
            }

            if (eventData == null || eventData.Count == 0)
            {
                AppMetrica.ReportEvent(eventName);

                return;
            }

            AppMetrica.ReportEvent(eventName, BuildJson(eventData));
        }

        private string BuildJson(Dictionary<string, string> eventData)
        {
            StringBuilder builder = new StringBuilder();
            builder.Append('{');

            foreach (KeyValuePair<string, string> pair in eventData)
            {
                if (builder.Length > 1)
                {
                    builder.Append(',');
                }

                builder.Append('"');
                builder.Append(Escape(pair.Key));
                builder.Append("\":\"");
                builder.Append(Escape(pair.Value));
                builder.Append('"');
            }

            builder.Append('}');

            return builder.ToString();
        }

        private string Escape(string value)
        {
            if (string.IsNullOrEmpty(value))
            {
                return string.Empty;
            }

            StringBuilder builder = new StringBuilder();

            foreach (char symbol in value)
            {
                if (symbol == '"' || symbol == '\\')
                {
                    builder.Append('\\');
                    builder.Append(symbol);
                }
                else if (symbol < ' ')
                {
                    builder.Append("\\u");
                    builder.Append(((int)symbol).ToString("x4", CultureInfo.InvariantCulture));
                }
                else
                {
                    builder.Append(symbol);
                }
            }

            return builder.ToString();
        }
    }
}
