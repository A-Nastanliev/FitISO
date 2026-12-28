using Android;

namespace FitISO.Maui.Platforms.Android
{
    public class NearbyPermission : Permissions.BasePlatformPermission
    {
        public override (string androidPermission, bool isRuntime)[] RequiredPermissions
        {
            get
            {
                var list = new List<(string, bool)>();

                if (OperatingSystem.IsAndroidVersionAtLeast(31))
                {
                    list.Add((Manifest.Permission.BluetoothAdvertise, true));
                    list.Add((Manifest.Permission.BluetoothConnect, true));
                    list.Add((Manifest.Permission.BluetoothScan, true));
                }
                else
                {
                    list.Add((Manifest.Permission.AccessFineLocation, true));
                }

                if (OperatingSystem.IsAndroidVersionAtLeast(33))
                    list.Add((Manifest.Permission.NearbyWifiDevices, true));

                if (OperatingSystem.IsAndroidVersionAtLeast(37))
                    list.Add(("android.permission.ACCESS_LOCAL_NETWORK", true));

                return list.ToArray();
            }
        }
    }
}