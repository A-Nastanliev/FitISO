using FitISO.Maui.ViewModels;

namespace FitISO.Maui.Views;

public partial class HistoryPage : ContentPage
{
    readonly HistoryPageViewModel viewModel;
    double heatmapShift;
    public HistoryPage(HistoryPageViewModel historyPageViewModel, HeatmapViewModel heatmapViewModel)
    {
        InitializeComponent();
        BindingContext = historyPageViewModel;
        viewModel = historyPageViewModel;

        HeatmapSection.Attach(heatmapViewModel);
    }

    protected async override void OnAppearing()
    {
        base.OnAppearing();
        ShiftHeatmap(0);
        await viewModel.LoadFirst();
        await HeatmapSection.RefreshIfStaleAsync();
    }

    void OnHistoryScrolled(object? sender, ItemsViewScrolledEventArgs e)
    {
        var hideDistance = HeatmapSection.Height + HeatmapSection.Margin.Top;
        if (hideDistance <= 0)
            return;

        var limit = Math.Clamp(e.VerticalOffset, 0, hideDistance);
        ShiftHeatmap(Math.Clamp(heatmapShift + e.VerticalDelta, 0, limit));
    }

    void ShiftHeatmap(double shift)
    {
        heatmapShift = shift;
        HeatmapSection.TranslationY = -shift;
        HeatmapSection.Opacity = shift <= 0 ? 1 : Math.Max(0, 1 - shift / (HeatmapSection.Height + HeatmapSection.Margin.Top));
    }
}
