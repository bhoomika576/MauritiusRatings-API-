using MauritiusRatings.API;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using MauritiusRatings.Model;

namespace MauritiusRatings
{
    public class Program
    {
        static async Task Main(string[] args)
        {
            // Create a host builder
            // A host builder is responsible for setting up and configuring an application.
            var host = Host.CreateDefaultBuilder(args)
                .ConfigureServices((context, services) =>
                {
                    // Register HttpClient and MauritiusRestaurantsRatingsAPIClient
                    services.AddHttpClient<MauritiusRestaurantsRatingsAPIClient>();

                    // In future, you can register more services here such as logging, database connection or other app settings
                    // Example format for logging can be services.AddLogging...
                    // Example format for databases can be services.AddDbContext<MyDbContext>...
                })
                .Build();

            // Resolve the MauritiusRestaurantsRatingsAPIClient and use it
            var ratingsApiClient = host.Services.GetRequiredService<MauritiusRestaurantsRatingsAPIClient>();

            // Example usage
            //var ratings = await ratingsApiClient.GetRatingsAsync();
            //foreach (var rating in ratings)
            //{
            //  Console.WriteLine($"{rating.Id}: {rating.RestaurantName} - {rating.Rating}/10 at {rating.Location}");
            //   }
            // }

            // Call ratings by ID
            // var ratingById = await ratingsApiClient.GetRatingByIdAsync(1);
            //  Console.WriteLine($"{ratingById.Id}: {ratingById.RestaurantName} - " + 
            //         $"{ratingById.Rating}/10 at {ratingById.Location}");

            //adding a new rating
            var newRating = new MauritiusRestaurantsRatings
            {
                RestaurantName = "Black Sheep",
                Rating = 9,
                Location = "Port Louis"
            };

            var addResponse = await ratingsApiClient.AddRatingAsync(newRating);
            Console.WriteLine($"Add Rating Response: Success={addResponse.IsSuccess}, Message={addResponse.Message}");
        }
    }
}