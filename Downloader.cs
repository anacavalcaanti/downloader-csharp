using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Net.Http;
using System.Threading.Tasks;

public class Downloader
{
    private static readonly HttpClient httpClient = new HttpClient();
    private static readonly ConcurrentBag<string> cache = new ConcurrentBag<string>();

    public static async Task Main(string[] args)
    {
        var downloadTasks = new List<Task>();

        for (int i = 0; i < 10; i++)
        {
            string url = $"https://example.com/data/{i}";
            downloadTasks.Add(DownloadAsync(url));
        }

        Console.WriteLine("Iniciando downloads...");

        await Task.WhenAll(downloadTasks);

        Console.WriteLine($"Downloads concluídos! Itens no cache: {cache.Count}");
    }

    private static async Task DownloadAsync(string url)
    {
        try
        {
            string data = await httpClient.GetStringAsync(url);
            cache.Add(data);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Erro ao baixar {url}: {ex.Message}");
        }
    }
}
