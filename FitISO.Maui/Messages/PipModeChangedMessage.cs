using CommunityToolkit.Mvvm.Messaging.Messages;

namespace FitISO.Maui.Messages
{
    public class PipModeChangedMessage : ValueChangedMessage<bool>
    {
        public PipModeChangedMessage(bool value) : base(value)
        {
        }
    }
}