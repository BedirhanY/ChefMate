using ChefMate.Models;
using ChefMate.Services;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Collections.ObjectModel;

namespace ChefMate.ViewModels
{
    public partial class MainViewModel : ObservableObject
    {
        private RecipeService _service;

        [ObservableProperty]
        string searchText;

        public ObservableCollection<Meal> Meals { get; } = new();

        public MainViewModel()
        {
            _service = new RecipeService();
        }

        [RelayCommand]
        async Task PerformSearch()
        {
            if (string.IsNullOrWhiteSpace(SearchText)) return;

            var results = await _service.SearchMealsAsync(SearchText);
            
            Meals.Clear();
            foreach (var meal in results)
            {
                Meals.Add(meal);
            }
        }

        // ÖZELLEŞTİRME: Şansıma Ne Çıkarsa Butonu Komutu
        [RelayCommand]
        async Task GetRandomMeal()
        {
            var meal = await _service.GetRandomMealAsync();
            if (meal != null)
            {
                var navigationParameter = new Dictionary<string, object>
                {
                    { "Meal", meal }
                };
                await Shell.Current.GoToAsync("DetailPage", navigationParameter);
            }
        }

        [RelayCommand]
        async Task GoToDetail(Meal meal)
        {
            if (meal == null) return;

            var navigationParameter = new Dictionary<string, object>
            {
                { "Meal", meal }
            };
            await Shell.Current.GoToAsync("DetailPage", navigationParameter);
        }
    }
}