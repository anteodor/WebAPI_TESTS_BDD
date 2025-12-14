using Newtonsoft.Json;
using RestSharp;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WebAPI_TESTS.RestfulBooker.Clients
{
    public class RestApiClient
    {
        private readonly RestClient _client;
        public RestResponse? Response { get; private set; }
        public int? LastCreatedBookingId { get; private set; }
        public string? Token { get; private set; }


        public RestApiClient(string baseUrl)
        {
            _client = new RestClient(baseUrl);
        }

        public async Task SendPostRequest(string endpoint, object body)
        {
            var request = new RestRequest(endpoint, Method.Post);

            request.AddHeader("Content-Type", "application/json");
            request.AddHeader("Accept", "application/json");

            var json = Newtonsoft.Json.JsonConvert.SerializeObject(body);
            request.AddStringBody(json, ContentType.Json);

            Response = await _client.ExecuteAsync(request);

            if (Response?.Content != null && Response.Content.Contains("bookingid"))
            {
                dynamic parsedJson = Newtonsoft.Json.JsonConvert.DeserializeObject(Response.Content);
                LastCreatedBookingId = parsedJson.bookingid;
            }
        }

        public async Task SendGetRequest(string endpoint)
        {
            var request = new RestRequest(endpoint, Method.Get);

            request.AddHeader("Accept", "application/json");

            Response = await _client.ExecuteAsync(request);
        }

        public async Task Authenticate()
        {
            var request = new RestRequest("/auth", Method.Post);

            var body = new
            {
                username = "admin",
                password = "password123"
            };

            request.AddHeader("Content-Type", "application/json");
            request.AddHeader("Accept", "application/json");

            var json = Newtonsoft.Json.JsonConvert.SerializeObject(body);
            request.AddStringBody(json, ContentType.Json);

            var response = await _client.ExecuteAsync(request);

            if (response.Content != null && response.Content.Contains("token"))
            {
                dynamic parsed = Newtonsoft.Json.JsonConvert.DeserializeObject(response.Content);
                Token = parsed.token;
            }
        }

        public async Task SendPutRequest(string endpoint, object body)
        {
            var request = new RestRequest(endpoint, Method.Put);

            request.AddHeader("Content-Type", "application/json");
            request.AddHeader("Accept", "application/json");
            request.AddHeader("Cookie", $"token={Token}");

            var json = Newtonsoft.Json.JsonConvert.SerializeObject(body);
            request.AddStringBody(json, ContentType.Json);

            Response = await _client.ExecuteAsync(request);
        }

        public async Task SendDeleteRequest(string endpoint)
        {
            var request = new RestRequest(endpoint, Method.Delete);

            request.AddHeader("Accept", "application/json");
            request.AddHeader("Cookie", $"token={Token}");

            Response = await _client.ExecuteAsync(request);
        }

    }
}
