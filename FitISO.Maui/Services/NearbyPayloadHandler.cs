#if ANDROID
using global::Android.Gms.Nearby.Connection;

namespace FitISO.Maui.Services
{
    internal sealed class NearbyPayloadHandler : PayloadCallback
    {
        readonly NearbyWorkoutTransport _owner;

        public NearbyPayloadHandler(NearbyWorkoutTransport owner) => _owner = owner;

        public override void OnPayloadReceived(string endpointId, Payload payload)
        {
            if (payload.PayloadType == Payload.Type.Bytes && payload.AsBytes() is { } bytes)
                _owner.OnBytes(bytes);
        }

        public override void OnPayloadTransferUpdate(string endpointId, PayloadTransferUpdate update) { }
    }
}
#endif
