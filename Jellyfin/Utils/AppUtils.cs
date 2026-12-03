using System;
using Windows.Security.ExchangeActiveSyncProvisioning;
using Windows.System.Profile;

namespace Jellyfin.Utils;

/// <summary>
/// Provides utility methods for application device form factor detection.
/// </summary>
public class AppUtils
{
    private static readonly Lazy<string> _consoleModel = new(ReadConsoleModel);
    private static bool? _isXbox = null;

    /// <summary>
    /// Gets a value indicating whether the current device is an Xbox or Holographic device.
    /// </summary>
    public static bool IsXbox
    {
        get
        {
            if (!_isXbox.HasValue)
            {
                var deviceType = GetDeviceFormFactorType();
                _isXbox = deviceType == DeviceFormFactorType.Xbox || deviceType == DeviceFormFactorType.Holographic;
            }

            return _isXbox.Value;
        }
    }

    /// <summary>
    /// Gets a value indicating whether the current console is an Xbox Series S.
    /// </summary>
    public static bool IsXboxSeriesS => _consoleModel.Value is "Xbox Series S";

    /// <summary>
    /// Gets the console model for diagnostics.
    /// </summary>
    public static string XboxModel => _consoleModel.Value ?? "Unknown";

    /// <summary>
    /// Gets the current applications version.
    /// </summary>
    public static Version AppVersion
    {
        get
        {
            var version = Windows.ApplicationModel.Package.Current.Id.Version;
            return new Version(version.Major, version.Minor, version.Build, version.Revision);
        }
    }

    /// <summary>
    /// Determines the device form factor type based on the device family.
    /// </summary>
    /// <returns>The <see cref="DeviceFormFactorType"/> of the current device.</returns>
    public static DeviceFormFactorType GetDeviceFormFactorType()
    {
        switch (AnalyticsInfo.VersionInfo.DeviceFamily)
        {
            case "Windows.Mobile":
                return DeviceFormFactorType.Mobile;
            case "Windows.Xbox":
                return DeviceFormFactorType.Xbox;
            case "Windows.Holographic":
                return DeviceFormFactorType.Holographic;
            default:
                return DeviceFormFactorType.Desktop;
        }
    }

    private static string? ReadConsoleModel()
    {
        if (GetDeviceFormFactorType() != DeviceFormFactorType.Xbox)
        {
            return null;
        }

        try
        {
            return new EasClientDeviceInformation().SystemProductName;
        }
        catch (Exception)
        {
            return null;
        }
    }
}
