using Microsoft.Azure.Cosmos;
using System;
using System.Threading.Tasks;

class Program
{
    private static readonly string connectionString = "your-cosmos-connection-string";
    private static readonly string databaseName = "WeatherDB";
    private static readonly string containerName = "Cities";

    static async Task Main()
    {
        CosmosClient client = new CosmosClient(connectionString);
        Database db = await client.CreateDatabaseIfNotExistsAsync(databaseName);
        Container container = await db.CreateContainerIfNotExistsAsync(containerName, "/cityId");

        await container.CreateItemAsync(new
        {
            id = Guid.NewGuid().ToString(),
            cityId = "kyiv",
            city = "Kyiv",
            temperature = 27,
            humidity = 55,
            date = DateTime.UtcNow.ToString("yyyy-MM-dd")
        });

        await container.CreateItemAsync(new
        {
            id = Guid.NewGuid().ToString(),
            cityId = "lviv",
            city = "Lviv",
            temperature = 22,
            humidity = 60,
            date = DateTime.UtcNow.ToString("yyyy-MM-dd")
        });

        await container.CreateItemAsync(new
        {
            id = Guid.NewGuid().ToString(),
            cityId = "odesa",
            city = "Odesa",
            temperature = 29,
            humidity = 50,
            date = DateTime.UtcNow.ToString("yyyy-MM-dd")
        });

        Console.WriteLine("Документи додано!");

        string today = DateTime.UtcNow.ToString("yyyy-MM-dd");

        var query = new QueryDefinition(
            "SELECT c.city, c.temperature, c.humidity, c.date FROM c WHERE c.temperature > 25 AND c.date = @date"
        ).WithParameter("@date", today);

        using FeedIterator<dynamic> result = container.GetItemQueryIterator<dynamic>(query);

        Console.WriteLine("\nМіста з температурою > 25°C:");

        while (result.HasMoreResults)
        {
            foreach (var item in await result.ReadNextAsync())
            {
                Console.WriteLine(item);
            }
        }
    }
}