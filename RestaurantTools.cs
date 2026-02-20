using System.ComponentModel;
using System.Text.Json;
using ModelContextProtocol.Server;

namespace LunchTimeMCP;

[McpServerToolType]
public sealed class RestaurantTools
{
    private readonly RestaurantService restaurantService;

    public RestaurantTools(RestaurantService restaurantService)
    {
        this.restaurantService = restaurantService;
    }

    // All tools implemented here...
    [McpServerTool, Description("Get a list of all restaurants available for lunch.")]
    public async Task<string> GetRestaurants()
    {
        var restaurants = await restaurantService.GetRestaurantsAsync();
        return JsonSerializer.Serialize(restaurants, RestaurantContext.Default.ListRestaurant);
    }

    [McpServerTool, Description("Get a restaurant by its ID.")]
    public async Task<string> GetRestaurant(
        [Description("The ID of the restaurant")] string id)
    {
        var restaurant = await restaurantService.GetRestaurantByIdAsync(id);
        
        if (restaurant == null)
        {
            return JsonSerializer.Serialize(new { 
                message = "Restaurant not found." 
            });
        }

        return JsonSerializer.Serialize(restaurant, RestaurantContext.Default.Restaurant);
    }

    [McpServerTool, Description("Get a restaurant by its name.")]
    public async Task<string> GetRestaurantByName(
        [Description("The name of the restaurant")] string name)
    {
        var restaurant = await restaurantService.GetRestaurantByNameAsync(name);
        
        if (restaurant == null)
        {
            return JsonSerializer.Serialize(new { 
                message = "Restaurant not found." 
            });
        }

        return JsonSerializer.Serialize(restaurant, RestaurantContext.Default.Restaurant);
    }

    [McpServerTool, Description("Add a new restaurant to the lunch options.")]
    public async Task<string> AddRestaurant(
        [Description("The name of the restaurant")] string name,
        [Description("The location/address of the restaurant")] string location,
        [Description("The type of food served (e.g., Italian, Mexican, Thai, etc.)")] string foodType)
    {
        var restaurant = await restaurantService.AddRestaurantAsync(name, location, foodType);
        return JsonSerializer.Serialize(restaurant, RestaurantContext.Default.Restaurant);
    }

    [McpServerTool, Description("Update an existing restaurant's information.")]
    public async Task<string> UpdateRestaurant(
        [Description("The ID of the restaurant to update")] string id,
        [Description("The new name of the restaurant")] string name,
        [Description("The new location/address of the restaurant")] string location,
        [Description("The new type of food served (e.g., Italian, Mexican, Thai, etc.)")] string foodType)
    {
        var restaurant = await restaurantService.UpdateRestaurantAsync(id, name, location, foodType);
        
        if (restaurant == null)
        {
            return JsonSerializer.Serialize(new { 
                message = "Restaurant not found. Could not update." 
            });
        }

        return JsonSerializer.Serialize(restaurant, RestaurantContext.Default.Restaurant);
    }

    [McpServerTool, Description("Delete a restaurant from the lunch options.")]
    public async Task<string> DeleteRestaurant(
        [Description("The ID of the restaurant to delete")] string id)
    {
        var deleted = await restaurantService.DeleteRestaurantAsync(id);
        
        if (!deleted)
        {
            return JsonSerializer.Serialize(new { 
                message = "Restaurant not found. Could not delete." 
            });
        }

        return JsonSerializer.Serialize(new { 
            message = "Restaurant successfully deleted." 
        });
    }

    [McpServerTool, Description("Pick a random restaurant from the available options for lunch.")]
    public async Task<string> PickRandomRestaurant()
    {
        var selectedRestaurant = await restaurantService.PickRandomRestaurantAsync();
        
        if (selectedRestaurant == null)
        {
            return JsonSerializer.Serialize(new { 
                message = "No restaurants available. Please add some restaurants first!" 
            });
        }

        return JsonSerializer.Serialize(new { 
            message = $"🍽️ Time for lunch at {selectedRestaurant.Name}!",
            restaurant = selectedRestaurant 
        });
    }

    [McpServerTool, Description("Get statistics about how many times each restaurant has been visited.")]
    public async Task<string> GetVisitStatistics()
    {
        var formattedStats = await restaurantService.GetFormattedVisitStatsAsync();
        return JsonSerializer.Serialize(formattedStats, RestaurantContext.Default.FormattedRestaurantStats);
    }
}