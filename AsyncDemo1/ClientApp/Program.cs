using System;
using System.Net.Http;
using System.Text.Json;
using System.Collections.Generic;
using System.Threading.Tasks;

public record Student(int Id, string Name);

class Program {
    static async Task Main(string[] args) {
        using var client = new HttpClient();

        while (true) {
            Console.Write("Enter uri or Exit: ");
            string? url = Console.ReadLine();

            if (string.IsNullOrEmpty(url) || url.ToLower() == "exit") break;

            try {
                // Gửi request GET
                var response = await client.GetStringAsync(url);
                Console.WriteLine($"Connected server at: {url}");
                
                // 1. In chuỗi JSON thô (Raw JSON)
                Console.WriteLine(response);

                // 2. Chuyển JSON thành List Student và in ra
                var students = JsonSerializer.Deserialize<List<Student>>(response, 
                    new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

                if (students != null) {
                    foreach (var s in students) {
                        Console.WriteLine($"Student: {s.Id} - {s.Name}");
                    }
                }
            }
            catch (Exception ex) {
                Console.WriteLine($"Error: {ex.Message}");
            }
        }
    }
}