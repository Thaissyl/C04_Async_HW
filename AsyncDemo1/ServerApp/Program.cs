using System;
using System.Net;
using System.Text;
using System.Text.Json;

// Định nghĩa cấu trúc dữ liệu Student
public record Student(int Id, string Name);

class Program {
    static void Main(string[] args) {
        var listener = new HttpListener();
        listener.Prefixes.Add("http://localhost:8888/");
        listener.Start();

        Console.WriteLine("Server started at http://localhost:8888/");
        Console.WriteLine("***************************");
        Console.WriteLine("Waiting for a connection ...");

        // Dữ liệu mẫu trả về
        var students = new[] {
            new Student(1, "Peter"),
            new Student(2, "Anna"),
            new Student(3, "Hana")
        };

        while (true) {
            var context = listener.GetContext();
            var request = context.Request;
            Console.WriteLine($"Client request Url: {request.Url}");

            // Chuyển danh sách Student sang JSON
            string json = JsonSerializer.Serialize(students);
            byte[] buffer = Encoding.UTF8.GetBytes(json);

            var response = context.Response;
            response.ContentType = "application/json";
            response.ContentLength64 = buffer.Length;
            response.OutputStream.Write(buffer, 0, buffer.Length);
            response.OutputStream.Close();

            Console.WriteLine("Sent response to client");
        }
    }
}