using System;
using System.IO;
using System.Net;
using System.Text;

namespace MyHttpServer;

internal class Server
{
    private const int _PORT = 8082;
    private const string _HOST = "localhost";

    static async Task Main(string[] args)
    {
        try
        {
            HttpListener server = new HttpListener();
            server.Prefixes.Add($"http://{_HOST}:{_PORT}/");
            server.Start();
            Console.WriteLine($"Server has been started on port {_PORT}");

            while (true)
            {
                HttpListenerContext ctx = await server.GetContextAsync();
                HttpListenerRequest request = ctx.Request;
                HttpListenerResponse response = ctx.Response;

                if (request.HttpMethod == "GET")
                {
                    string id = request.QueryString["id"];
                    string rawPath = request.Url.AbsolutePath.TrimStart('/');

                    if (!string.IsNullOrEmpty(rawPath))
                    {
                        string fullPath = Path.Combine("www", rawPath);
                        string contentType = GetTypeContent(Path.GetExtension(fullPath));

                        if (File.Exists(fullPath) && contentType != string.Empty)
                        {
                            byte[] content = File.ReadAllBytes(fullPath);
                            response.ContentLength64 = content.Length;
                            response.ContentType = contentType + "; charset=utf-8";
                            await response.OutputStream.WriteAsync(content, 0, content.Length);
                        }
                        else
                        {
                            response.StatusCode = 404;
                        }
                    }
                    else if (!string.IsNullOrEmpty(id))
                    {
                        string carHtml = id switch
                        {
                            "1" => "<h2>BMW M4</h2><p>Потужність і німецька точність.</p><img src='images/bmw.png' alt='BMW M4'>",
                            "2" => "<h2>Tesla Model S</h2><p>Електричне майбутнє — вже сьогодні.</p><img src='images/tesla.png' alt='Tesla Model S'>",
                            "3" => "<h2>Mercedes AMG GT</h2><p>Швидкість і комфорт у кожній деталі.</p><img src='images/mercedes.png' alt='Mercedes AMG GT'>",
                            _ => "<p>Машина не знайдена</p>"
                        };

                        string html = $@"
                        <!DOCTYPE html>
                        <html lang='uk'>
                        <head>
                            <meta charset='UTF-8'>
                            <meta name='viewport' content='width=device-width, initial-scale=1.0'>
                            <title>Деталі машини</title>
                            <style>
                                body {{ font-family: 'Segoe UI', sans-serif; text-align: center; padding: 20px; background:#f4f4f4; }}
                                img {{ width: 50%; height: auto; margin: 20px 0; }}
                                a {{ display:inline-block; margin-top:20px; text-decoration:none; color:#0066cc; font-weight:bold; }}
                                h2 {{ color:#0066cc; }}
                            </style>
                        </head>
                        <body>
                            {carHtml}
                            <br>
                            <a href='/'>Назад до галереї</a>
                        </body>
                        </html>";

                        byte[] buffer = Encoding.UTF8.GetBytes(html);
                        response.ContentLength64 = buffer.Length;
                        response.ContentType = "text/html; charset=utf-8";
                        await response.OutputStream.WriteAsync(buffer, 0, buffer.Length);
                    }
                    else
                    {
                        // index.html
                        string fullPath = Path.Combine("www", "index.html");
                        if (File.Exists(fullPath))
                        {
                            byte[] content = File.ReadAllBytes(fullPath);
                            response.ContentLength64 = content.Length;
                            response.ContentType = "text/html; charset=utf-8";
                            await response.OutputStream.WriteAsync(content, 0, content.Length);
                        }
                        else
                        {
                            response.StatusCode = 404;
                        }
                    }
                }
                else
                {
                    response.StatusCode = 404;
                }

                response.OutputStream.Close();
                response.Close();
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }

    static string GetTypeContent(string ext)
    {
        return ext.ToLower() switch
        {
            ".css" => "text/css",
            ".png" => "image/png",
            ".jpg" => "image/jpeg",
            ".jpeg" => "image/jpeg",
            ".html" => "text/html",
            _ => string.Empty
        };
    }
}
