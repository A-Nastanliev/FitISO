#if ANDROID
using global::Android.Gms.Nearby.Connection;

namespace FitISO.Maui.Services
{
    internal sealed class NearbyLifecycleCallback : ConnectionLifecycleCallback
    {
        readonly NearbyWorkoutTransport _owner;

        public NearbyLifecycleCallback(NearbyWorkoutTransport owner) => _owner = owner;

        public override void OnConnectionInitiated(string endpointId, ConnectionInfo info) =>
            _owner.OnConnectionInitiated(endpointId, info);

        public override void OnConnectionResult(string endpointId, ConnectionResolution resolution) =>
            _owner.OnConnectionResult(endpointId, resolution);

        public override void OnDisconnected(string endpointId) =>
            _owner.OnEndpointDisconnected(endpointId);
    }
}
#endif
