using System.Net.Http.Json;
using System.Security.Cryptography.X509Certificates;
using MauritiusRatings.Model;

namespace MauritiusRatings.API
{
    public class MauritiusRestaurantsRatingsAPIClient
    {
        private readonly HttpClient _httpClient;
        private readonly string _baseUrl = "https://personal-jng9kzln-dev.outsystems.app/UTM/rest/MauritiusRestaurants";

        public MauritiusRestaurantsRatingsAPIClient(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        // GET All ratings
        public async Task<List<MauritiusRestaurantsRatings>> GetRatingsAsync()
        {
            // Response from api (default response type is HttpResponseMessage)
            var response = await _httpClient.GetAsync($"{_baseUrl}/GetRatings");
            response.EnsureSuccessStatusCode();

            // Converts HttpResponseMessage Content to List<MauritiusRestaurantsRatings>
            var parsedResponse = await response.Content.ReadFromJsonAsync<List<MauritiusRestaurantsRatings>>();

            return parsedResponse;
        }

        //Get rating by Id
        public async Task<MauritiusRestaurantsRatings> GetRatingByIdAsync(int id)
        {
            var response = await _httpClient.GetAsync($"{_baseUrl}/GetRatingById?Id={id}");
            response.EnsureSuccessStatusCode();

            return await response.Content.ReadFromJsonAsync<MauritiusRestaurantsRatings>();


        }

            public async Task<RatingsApiResponse> AddRatingAsync(MauritiusRestaurantsRatings newRating)
            {
                var response = await _httpClient.PostAsJsonAsync($"{_baseUrl}/AddRating", newRating);  
                response.EnsureSuccessStatusCode();

                return await response.Content.ReadFromJsonAsync<RatingsApiResponse>();
            }
        }
    }
