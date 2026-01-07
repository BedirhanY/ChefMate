using ChefMate.Models;
using ChefMate.Services;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace ChefMate.ViewModels
{
    [QueryProperty(nameof(Meal), "Meal")]
    public partial class DetailViewModel : ObservableObject
    {
        private RecipeService _service;

        [ObservableProperty]
        Meal meal;

        public DetailViewModel()
        {
            _service = new RecipeService();
        }

        [RelayCommand]
        async Task SaveFavorite()
        {
            await _service.AddToFavoritesAsync(Meal);
            await App.Current.MainPage.DisplayAlert("Harika!", $"{Meal.strMeal} favorilere eklendi!", "Tamam");
        }
    }
}