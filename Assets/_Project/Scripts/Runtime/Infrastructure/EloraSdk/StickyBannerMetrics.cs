using System;
using UnityEngine;

namespace _Project.Infrastructure.EloraSdk
{
    public class StickyBannerMetrics
    {
        private const string UnityPlayerClassName = "com.unity3d.player.UnityPlayer";
        private const string BannerAdSizeClassName = "com.yandex.mobile.ads.banner.BannerAdSize";
        private const string CurrentActivityFieldName = "currentActivity";
        private const string StickySizeMethodName = "sticky";
        private const string HeightInPixelsMethodName = "getHeightInPixels";
        private const string ResourcesMethodName = "getResources";
        private const string DisplayMetricsMethodName = "getDisplayMetrics";
        private const string DensityFieldName = "density";
        private const float EstimatedHeightFraction = 0.0625f;
        private const float MaxHeightFraction = 0.25f;

        public float MeasureHeightPixels()
        {
            float measured = MeasureOnDevice();

            if (measured <= 0f)
            {
                measured = Screen.height * EstimatedHeightFraction;
            }

            return Mathf.Min(measured, Screen.height * MaxHeightFraction);
        }

        private float MeasureOnDevice()
        {
            if (Application.platform != RuntimePlatform.Android)
            {
                return 0f;
            }

            try
            {
                using (AndroidJavaClass player = new AndroidJavaClass(UnityPlayerClassName))
                using (AndroidJavaObject activity = player.GetStatic<AndroidJavaObject>(CurrentActivityFieldName))
                {
                    int widthDp = MeasureWidthDp(activity);

                    if (widthDp <= 0)
                    {
                        return 0f;
                    }

                    return MeasureStickyHeight(activity, widthDp);
                }
            }
            catch (Exception)
            {
                return 0f;
            }
        }

        private float MeasureStickyHeight(AndroidJavaObject activity, int widthDp)
        {
            using (AndroidJavaClass adSize = new AndroidJavaClass(BannerAdSizeClassName))
            using (AndroidJavaObject sticky = adSize.CallStatic<AndroidJavaObject>(StickySizeMethodName, activity, widthDp))
            {
                return sticky.Call<int>(HeightInPixelsMethodName, activity);
            }
        }

        private int MeasureWidthDp(AndroidJavaObject activity)
        {
            float density = MeasureDensity(activity);

            if (density <= 0f)
            {
                return 0;
            }

            Rect safeArea = Screen.safeArea;
            float inset = Mathf.Max(safeArea.xMin, Screen.width - safeArea.xMax);

            return (int)((Screen.width - 2f * inset) / density);
        }

        private float MeasureDensity(AndroidJavaObject activity)
        {
            using (AndroidJavaObject resources = activity.Call<AndroidJavaObject>(ResourcesMethodName))
            using (AndroidJavaObject metrics = resources.Call<AndroidJavaObject>(DisplayMetricsMethodName))
            {
                return metrics.Get<float>(DensityFieldName);
            }
        }
    }
}
