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
    public class DeleteBookingSteps
    {
        private readonly RestApiClient _client;

        public DeleteBookingSteps(RestApiClient client)
        {
            _client = client;
        }

        [When(@"I send DELETE request to the booking by id")]
        public async Task WhenSendDeleteRequest()
        {
            var endpoint = $"/booking/{_client.LastCreatedBookingId}";
            await _client.SendDeleteRequest(endpoint);
        }

        [Then(@"the response status code should be 201")]
        public void ThenResponseStatusShouldBe201()
        {
            _client.Response!.StatusCode.Should().Be(System.Net.HttpStatusCode.Created);
        }
    }
}
