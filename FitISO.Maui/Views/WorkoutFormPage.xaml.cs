using FitISO.Maui.ViewModels;

namespace FitISO.Maui.Views;

public partial class WorkoutFormPage : ContentPage
{
	
	public WorkoutFormPage(WorkoutFormViewModel workoutFormViewModel)
	{
		InitializeComponent();
		BindingContext = workoutFormViewModel;
	}
}