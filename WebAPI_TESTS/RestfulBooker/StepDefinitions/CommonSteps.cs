using FluentAssertions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WebAPI_TESTS.RestfulBooker.Clients;
using WebAPI_TESTS.RestfulBooker.Clients.DTO;

namespace WebAPI_TESTS.RestfulBooker.StepDefinitions
{
    [Binding]
    public class CommonSteps
    {
        private readonly RestApiClient _client;
        private BookingPayload _payload;

        public CommonSteps(RestApiClient client)
        {
            _client = client;
        }

        [Then(@"the response status code should be 200")]
        public void ThenStatusCodeShouldBe200()
        {
            _client.Response!.StatusCode.Should().Be(System.Net.HttpStatusCode.OK);
        }

        [Then(@"the response should contain ""(.*)""")]
        public void ThenResponseShouldContain(string field)
        {
            _client.Response!.Content!.ToLower().Should().Contain(field.ToLower());
        }

        [Given(@"a booking exists")]
        public async Task GivenABookingExists()
        {
            _payload = new BookingPayload();
            await _client.SendPostRequest("/booking", _payload);

            _client.LastCreatedBookingId.Should().NotBeNull("booking should be created before retrieving or update");
        }

        [Given(@"I am authenticated")]
        public async Task GivenIAmAuthenticated()
        {
            await _client.Authenticate();

            _client.Token.Should().NotBeNull("token is required for authorized actions");
        }
    }
}
