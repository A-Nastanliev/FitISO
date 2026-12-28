using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using FitISO.Maui.Services;
using FitISO.Sharing.Session;
using FitISO.Sharing.Snapshots;
using FitISO.Sharing.Transport;
using FitISO.Maui.Services.Partner;
using FitISO.Maui.Views;
#if ANDROID
using FitISO.Maui.Platforms.Android;
#endif

namespace FitISO.Maui.ViewModels
{
    public partial class TrainTogetherViewModel : ObservableObject, IDisposable
    {
        readonly IPairingTransport _transport;
        readonly PartnerSessionCoordinator _coordinator;
        readonly WorkoutSnapshotPublisher _publisher;
        string? _endedName;
        bool _partnerEnded;
        bool _pairingPromptOpen;
        bool _navigating;

        [ObservableProperty]
        [NotifyPropertyChangedFor(nameof(IsOff), nameof(IsSearching), nameof(IsReconnecting),
            nameof(IsConnected), nameof(IsConnectionLost), nameof(IsPartnerEnded), nameof(IsCardVisible),
            nameof(TileGlyph), nameof(TileText), nameof(TileSubText), nameof(IsTileActive), nameof(CanDisconnect))]
        TrainTogetherStatus status = TrainTogetherStatus.Off;

        [ObservableProperty]
        [NotifyPropertyChangedFor(nameof(HasPartnerName), nameof(TileText))]
        string? partnerName;

        public bool HasPartnerName => !string.IsNullOrEmpty(PartnerName);

        [ObservableProperty]
        bool isStarting;

        public bool IsOff => Status == TrainTogetherStatus.Off;
        public bool IsSearching => Status == TrainTogetherStatus.Searching;
        public bool IsReconnecting => Status == TrainTogetherStatus.Reconnecting;
        public bool IsConnected => Status == TrainTogetherStatus.Connected;
        public bool IsConnectionLost => Status == TrainTogetherStatus.ConnectionLost;
        public bool IsPartnerEnded => Status == TrainTogetherStatus.PartnerEnded;
        public bool IsCardVisible => Status != TrainTogetherStatus.Off;

        public WorkoutSnapshot? PartnerSnapshot => _coordinator.PartnerSnapshot;

        public DateTime PartnerTimeToLocal(DateTime partnerUtc) => _coordinator.PartnerTimeToLocal(partnerUtc);

        public string TileGlyph => Status switch
        {
            TrainTogetherStatus.Off => "\uE7FE",
            TrainTogetherStatus.Searching => "\uE1A3",
            TrainTogetherStatus.Reconnecting => "\uE5D5",
            TrainTogetherStatus.Connected => "\uE7FD",
            TrainTogetherStatus.ConnectionLost => "\uE000",
            TrainTogetherStatus.PartnerEnded => "\uE5CD",
            _ => "\uE7FE"
        };

        public string TileText => Status switch
        {
            TrainTogetherStatus.Off => "Train together",
            TrainTogetherStatus.Searching => "Searching…",
            TrainTogetherStatus.Reconnecting => "Reconnecting…",
            TrainTogetherStatus.Connected => PartnerName ?? "Partner",
            TrainTogetherStatus.ConnectionLost => "Connection lost",
            TrainTogetherStatus.PartnerEnded => "Partner finished",
            _ => "Train together"
        };

        public string? TileSubText => Status switch
        {
            TrainTogetherStatus.Connected => "Tap to view",
            TrainTogetherStatus.Searching => "Tap to cancel",
            TrainTogetherStatus.Reconnecting => "Hold 3s to leave",
            TrainTogetherStatus.ConnectionLost => "Tap to retry",
            TrainTogetherStatus.PartnerEnded => "Tap to dismiss",
            _ => null
        };

        public bool IsTileActive =>
            Status is TrainTogetherStatus.Searching
                   or TrainTogetherStatus.Reconnecting
                   or TrainTogetherStatus.Connected;

        public bool CanDisconnect =>
            Status is TrainTogetherStatus.Connected
                   or TrainTogetherStatus.Reconnecting
                   or TrainTogetherStatus.ConnectionLost;

        public TrainTogetherViewModel(IPairingTransport transport, PartnerSessionCoordinator coordinator, WorkoutSnapshotPublisher publisher)
        {
            _transport = transport;
            _coordinator = coordinator;
            _publisher = publisher;

            _transport.StateChanged += OnTransportStateChanged;
            _transport.PairingRequested += OnPairingRequested;
            _coordinator.PartnerUpdated += OnPartnerUpdated;
            _publisher.SessionEnded += OnOwnSessionEnded;
        }

        [RelayCommand]
        async Task TileTapped()
        {
            switch (Status)
            {
                case TrainTogetherStatus.Off:
                    await Start();
                    break;

                case TrainTogetherStatus.Connected:
                    await OpenPartnerPageAsync();
                    break;

                case TrainTogetherStatus.ConnectionLost:
                    await Reconnect();
                    break;

                case TrainTogetherStatus.Searching:
                case TrainTogetherStatus.PartnerEnded:
                    await StopSessionAsync();
                    break;

                case TrainTogetherStatus.Reconnecting:
                    break;
            }
        }

        async Task OpenPartnerPageAsync()
        {
            if (_navigating) return;
            _navigating = true;
            try
            {
                await Shell.Current.GoToAsync(nameof(PartnerWorkoutPage));
            }
            finally
            {
                _navigating = false;
            }
        }

        [RelayCommand]
        async Task Start()
        {
            if (IsStarting || !IsOff) return;

            IsStarting = true;
            try
            {
                if (!await EnsurePermissionAsync())
                    return;

                await _transport.StartAsync();
                Refresh();
            }
            catch (Exception ex)
            {
                var message =
                    "Couldn't start searching for a partner. Make sure Bluetooth and Wi-Fi are on" +
                    " (and Location on Android 11 or older), then try again.";

#if DEBUG
                message += $"\n\n{ex}";
#endif

                await ShowAlertAsync("Train together", message);
                Refresh();
            }
            finally
            {
                IsStarting = false;
            }
        }

        [RelayCommand]
        Task Stop() => StopSessionAsync();

        async Task StopSessionAsync()
        {
            _partnerEnded = false;
            _endedName = null;

            try
            {
                await _transport.StopAsync();
            }
            catch
            {
            }
            finally
            {
                _coordinator.ResetPartner();
                Refresh();
            }
        }

        [RelayCommand]
        async Task Reconnect()
        {
            try
            {
                await _transport.ReconnectAsync();
            }
            catch (Exception ex)
            {
                await ShowAlertAsync("Train together", "Couldn't reconnect.\n\n" + ex.Message);
            }

            Refresh();
        }

        static async Task<bool> EnsurePermissionAsync()
        {
#if ANDROID
            var status = await Permissions.CheckStatusAsync<NearbyPermission>();
            if (status != PermissionStatus.Granted)
                status = await Permissions.RequestAsync<NearbyPermission>();

            if (status == PermissionStatus.Granted)
                return true;

            bool openSettings = await Shell.Current.DisplayAlertAsync(
                "Permission needed",
                "Train together needs the \"Nearby devices\" permission to find your partner's phone.",
                "Open settings", "Cancel");

            if (openSettings)
                AppInfo.ShowSettingsUI();

            return false;
#else
            await Task.CompletedTask;
            return false;
#endif
        }

        void OnTransportStateChanged(object? sender, TransportState state) =>
            MainThread.BeginInvokeOnMainThread(Refresh);

        void OnPairingRequested(object? sender, PairingRequest request) =>
            MainThread.BeginInvokeOnMainThread(async () => await HandlePairingRequestAsync(request));

        async Task HandlePairingRequestAsync(PairingRequest request)
        {
            if (_pairingPromptOpen)
            {
                try { request.Reject(); } catch { }
                return;
            }

            _pairingPromptOpen = true;
            bool accept;
            try
            {
                accept = await Shell.Current.DisplayAlertAsync(
                    "Train together",
                    $"Pair with {request.PartnerName}?\n\nCode: {request.Code}\n\n" +
                    "Only accept if the same code is shown on their phone.",
                    "Pair", "Cancel");
            }
            catch
            {
                accept = false;
            }
            finally
            {
                _pairingPromptOpen = false;
            }

            if (accept)
            {
                try
                {
                    request.Accept();
                    return;
                }
                catch
                {
                }
            }
            else
            {
                try { request.Reject(); } catch { }
            }

            await StopSessionAsync();
        }

        void OnPartnerUpdated(object? sender, EventArgs e) =>
            MainThread.BeginInvokeOnMainThread(async () =>
            {
                if (_coordinator.PartnerFinished && !_partnerEnded && !IsOff)
                {
                    _endedName = _transport.PartnerName ?? PartnerName;
                    _partnerEnded = true;

                    await _transport.StopAsync();
                    Refresh();
                }

                OnPropertyChanged(nameof(PartnerSnapshot));
            });

        void OnOwnSessionEnded(object? sender, EventArgs e) =>
            MainThread.BeginInvokeOnMainThread(async () =>
            {
                if (IsOff) return;
                await StopSessionAsync();
            });

        void Refresh()
        {
            if (_partnerEnded)
            {
                PartnerName = _endedName;
                Status = TrainTogetherStatus.PartnerEnded;
                OnPropertyChanged(nameof(PartnerSnapshot));
                return;
            }

            PartnerName = _transport.PartnerName;

            Status = _transport.State switch
            {
                TransportState.Connected => TrainTogetherStatus.Connected,
                TransportState.Connecting => _transport.PartnerName is null
                    ? TrainTogetherStatus.Searching
                    : TrainTogetherStatus.Reconnecting,
                _ => _transport.ConnectionLost
                    ? TrainTogetherStatus.ConnectionLost
                    : TrainTogetherStatus.Off
            };

            OnPropertyChanged(nameof(PartnerSnapshot));
        }

        static Task ShowAlertAsync(string title, string message) =>
            MainThread.InvokeOnMainThreadAsync(() => Shell.Current.DisplayAlertAsync(title, message, "OK"));

        public void Dispose()
        {
            _transport.StateChanged -= OnTransportStateChanged;
            _transport.PairingRequested -= OnPairingRequested;
            _coordinator.PartnerUpdated -= OnPartnerUpdated;
            _publisher.SessionEnded -= OnOwnSessionEnded;
        }
    }
}