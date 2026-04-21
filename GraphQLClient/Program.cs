using GraphQL;
using GraphQL.Client.Http;
using GraphQL.Client.Serializer.Newtonsoft;
using Newtonsoft.Json;

class Program
{
    static async Task Main()
    {
        var client = new GraphQLHttpClient(
            "https://localhost:5001/graphql",
            new NewtonsoftJsonSerializer());

        var request = new GraphQLRequest
        {
            Query = @"query {
                getFreeSeats(sessionId: 1)
            }"
        };

        var response = await client.SendQueryAsync<dynamic>(request);

        Console.WriteLine(JsonConvert.SerializeObject(response.Data, Formatting.Indented));
    }
}
