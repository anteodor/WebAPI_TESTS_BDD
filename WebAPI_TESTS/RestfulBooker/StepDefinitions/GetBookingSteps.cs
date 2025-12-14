using FluentAssertions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WebAPI_TESTS.RestfulBooker.Clients;

namespace WebAPI_TESTS.RestfulBooker.StepDefinitions
{
    [Binding]
    public class GetBookingSteps
    {
        private readonly RestApiClient _client;

        public GetBookingSteps(RestApiClient client)
        {
            _client = client;
        }

        [When(@"I send GET request to the booking by id")]
        public async Task WhenISendGETRequest()
        {
            var endpoint = $"/booking/{_client.LastCreatedBookingId}";
            await _client.SendGetRequest(endpoint);
        }
    }
}
