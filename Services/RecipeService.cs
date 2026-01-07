using ChefMate.Models;
using Newtonsoft.Json;
using SQLite;

namespace ChefMate.Services
{
    public class RecipeService
    {
        private SQLiteAsyncConnection _database;
        private HttpClient _httpClient;

        public RecipeService()
        {
            _httpClient = new HttpClient();
            SetUpDb();
        }

        private async void SetUpDb()
        {
            if (_database == null)
            {
                string dbPath = Path.Combine(FileSystem.AppDataDirectory, "chefmate.db3");
                _database = new SQLiteAsyncConnection(dbPath);
                await _database.CreateTableAsync<Meal>();
            }
        }

        public async Task<List<Meal>> SearchMealsAsync(string query)
        {
            try
            {
                var response = await _httpClient.GetStringAsync($"https://www.themealdb.com/api/json/v1/1/search.php?s={query}");
                var data = JsonConvert.DeserializeObject<MealResponse>(response);
                return data?.meals ?? new List<Meal>();
            }
            catch
            {
                return new List<Meal>();
            }
        }

        // ÖZELLEŞTİRME: Rastgele yemek getiren fonksiyon
        public async Task<Meal> GetRandomMealAsync()
        {
            try
            {
                var response = await _httpClient.GetStringAsync("https://www.themealdb.com/api/json/v1/1/random.php");
                var data = JsonConvert.DeserializeObject<MealResponse>(response);
                return data?.meals?.FirstOrDefault();
            }
            catch
            {
                return null;
            }
        }

        public async Task AddToFavoritesAsync(Meal meal)
        {
            await _database.InsertOrReplaceAsync(meal);
        }

        public async Task RemoveFromFavoritesAsync(Meal meal)
        {
            await _database.DeleteAsync(meal);
        }

        public async Task<List<Meal>> GetFavoritesAsync()
        {
            return await _database.Table<Meal>().ToListAsync();
        }
    }
}