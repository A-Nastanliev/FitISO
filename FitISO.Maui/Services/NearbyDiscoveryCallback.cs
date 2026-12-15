#if ANDROID
using global::Android.Gms.Nearby.Connection;

namespace FitISO.Maui.Services
{
    internal sealed class NearbyDiscoveryCallback : EndpointDiscoveryCallback
    {
        readonly NearbyWorkoutTransport _owner;

        public NearbyDiscoveryCallback(NearbyWorkoutTransport owner) => _owner = owner;

        public override void OnEndpointFound(string endpointId, DiscoveredEndpointInfo info) =>
            _owner.OnEndpointFound(endpointId, info);

        public override void OnEndpointLost(string endpointId) { }
    }
}
#endif
