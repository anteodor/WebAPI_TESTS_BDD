using Newtonsoft.Json;
using RestSharp;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace WebAPI_TESTS.ReqRes.Client
{
    public class ConduitApiClient
    {
        private readonly RestClient _client;
        public RestResponse? Response { get; private set; }
        public string? Token { get; private set; }
        public string? LastArticleSlug { get; private set; }

        public ConduitApiClient()
        {
            _client = new RestClient("https://api.realworld.show/api");
        }

        private RestRequest CreateRequest(string endpoint, Method method, bool authRequired = false)
        {
            var request = new RestRequest(endpoint, method);
            request.AddHeader("Content-Type", "application/json");
            request.AddHeader("Accept", "application/json");

            if (authRequired && !string.IsNullOrEmpty(Token))
            {
                request.AddHeader("Authorization", $"Token {Token}");
            }

            return request;
        }

        public async Task RegisterRandomUserAsync()
        {
            var guid = Guid.NewGuid().ToString("N").Substring(0, 8);
            var email = $"test_{guid}@example.com";
            var username = $"user_{guid}";

            var body = new
            {
                user = new
                {
                    email,
                    password = "Test1234",
                    username
                }
            };

            var request = CreateRequest("/users", Method.Post);
            var json = JsonConvert.SerializeObject(body);
            request.AddStringBody(json, ContentType.Json);

            Response = await _client.ExecuteAsync(request);


            if (Response.StatusCode != HttpStatusCode.Created)
            {
                throw new Exception($"User registration failed: {Response.StatusCode}, {Response.Content}");
            }

            dynamic parsed = JsonConvert.DeserializeObject(Response.Content!);
            Token = parsed.user.token;
        }

        public async Task CreateArticleAsync(string title, string description, string body)
        {
            var req = CreateRequest("/articles", Method.Post, authRequired: true);

            var payload = new
            {
                article = new
                {
                    title,
                    description,
                    body,
                    tagList = new[] { "testing", "bdd", "reqnroll" }
                }
            };

            var json = JsonConvert.SerializeObject(payload);
            req.AddStringBody(json, ContentType.Json);

            Response = await _client.ExecuteAsync(req);

            if (Response.StatusCode != HttpStatusCode.OK &&
                Response.StatusCode != HttpStatusCode.Created)
            {
                throw new Exception($"Create article failed: {Response.StatusCode}, {Response.Content}");
            }

            dynamic parsed = JsonConvert.DeserializeObject(Response.Content!);
            LastArticleSlug = parsed.article.slug;
            Console.WriteLine("Created SLUG: " + LastArticleSlug);

        }

        public async Task GetArticleAsync()
        {
            if (string.IsNullOrEmpty(LastArticleSlug))
                throw new InvalidOperationException("No article slug saved");

            var req = CreateRequest($"/articles/{LastArticleSlug}", Method.Get, authRequired: true);
            Response = await _client.ExecuteAsync(req);
        }

        public async Task UpdateArticleAsync(string newTitle, string? newDescription = null)
        {
            if (string.IsNullOrEmpty(LastArticleSlug))
                throw new InvalidOperationException("No article slug saved");

            Console.WriteLine("GET SLUG: " + LastArticleSlug);

            var req = CreateRequest($"/articles/{LastArticleSlug}", Method.Put, authRequired: true);

            var payload = new
            {
                article = new
                {
                    title = newTitle,
                    description = newDescription
                }
            };

            var json = JsonConvert.SerializeObject(payload);
            req.AddStringBody(json, ContentType.Json);

            Response = await _client.ExecuteAsync(req);
        }

        public async Task DeleteArticleAsync()
        {
            if (string.IsNullOrEmpty(LastArticleSlug))
                throw new InvalidOperationException("No article slug saved");

            var req = CreateRequest($"/articles/{LastArticleSlug}", Method.Delete, authRequired: true);
            Response = await _client.ExecuteAsync(req);
        }
    }
}
