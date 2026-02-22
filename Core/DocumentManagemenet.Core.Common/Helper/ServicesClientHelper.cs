using System.Net.Http.Headers;
using System.Net.Http.Json;

namespace DocumentManagemenet.Core.Common.Helper;

public class ServicesClientHelper
{
    public static async Task<HttpContent> PostServicesAsync<TRequest>(string token, string servicesAdress, TRequest model)
        where TRequest : class
    {
        HttpClient httpClient = new HttpClient();
        httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
        var result = await httpClient.PostAsJsonAsync(new Uri(servicesAdress), model);
        result.EnsureSuccessStatusCode();
        return result.Content;
    }
}
