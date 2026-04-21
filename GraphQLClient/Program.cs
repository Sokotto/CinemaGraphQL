using GraphQL;
using GraphQL.Client.Http;
using GraphQL.Client.Serializer.Newtonsoft;
using System.Collections;
using Newtonsoft.Json;

class Program
{
    static async Task Main()
    {
        var client = new GraphQLHttpClient(
            "http://localhost:5000/graphql",
            new NewtonsoftJsonSerializer());

        var request = new GraphQLRequest
        {
            Query = @"
            query {
                getFreeSeats(sessionId: 1)
            }"
        };

        var response = await client.SendQueryAsync<dynamic>(request);
        //Console.WriteLine(response.Data);
        Console.WriteLine(JsonConvert.SerializeObject(response.Data, Formatting.Indented)); 
    }
}

//Примеры запросов

//Свободные места
//query {
//  getFreeSeats(sessionId: 1)
//}

//Репертуар
//query {
//  getSessions(from: "2026-01-01", to: "2026-12-31") {
//    id
//    startTime
//  }
//}

//Доход
//query {
//  getSoldTicketsSum(sessionId: 1)
//}
