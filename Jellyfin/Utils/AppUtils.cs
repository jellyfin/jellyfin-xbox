using System;
using Windows.System.Profile;

namespace Jellyfin.Utils;

/// <summary>
/// Provides utility methods for application device form factor detection.
/// </summary>
public class AppUtils
{
    private const uint GamingDeviceVendorIdMicrosoft = 0xC2EC5032;
    private const uint GamingDeviceDeviceIdXboxSeriesS = 0x1D27FABB;
    private const uint GamingDeviceDeviceIdXboxSeriesX = 0x2F7A3DFF;

    private static readonly Lazy<uint?> _xboxDeviceId = new(ReadXboxDeviceId);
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
    public static bool IsXboxSeriesS => _xboxDeviceId.Value == GamingDeviceDeviceIdXboxSeriesS;

    /// <summary>
    /// Gets the console model for diagnostics.
    /// </summary>
    public static string XboxModel => _xboxDeviceId.Value switch
    {
        GamingDeviceDeviceIdXboxSeriesS => "Xbox Series S",
        GamingDeviceDeviceIdXboxSeriesX => "Xbox Series X",
        uint id => $"Xbox model 0x{id:X8}",
        _ => "Unknown",
    };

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

    private static uint? ReadXboxDeviceId()
    {
        if (GetDeviceFormFactorType() != DeviceFormFactorType.Xbox)
        {
            return null;
        }

        try
        {
            return GetGamingDeviceModelInformation(out var info) >= 0 && info._vendorId == GamingDeviceVendorIdMicrosoft
                ? info._deviceId
                : null;
        }
        catch (DllNotFoundException)
        {
            return null;
        }
        catch (EntryPointNotFoundException)
        {
            return null;
        }
    }

    [System.Runtime.InteropServices.DllImport("api-ms-win-gaming-deviceinformation-l1-1-0.dll")]
    private static extern int GetGamingDeviceModelInformation(out GamingDeviceModelInformation info);

    [System.Runtime.InteropServices.StructLayout(System.Runtime.InteropServices.LayoutKind.Sequential)]
    private struct GamingDeviceModelInformation
    {
        public uint _vendorId;
        public uint _deviceId;
    }
}
