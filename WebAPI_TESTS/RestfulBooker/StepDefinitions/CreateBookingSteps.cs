using FluentAssertions;
using Reqnroll;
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
    public class CreateBookingSteps
    {
        private readonly RestApiClient _client;
        private BookingPayload _payload;

        public CreateBookingSteps(RestApiClient client)
        {
            _client = client;
        }

        [Given(@"I have a valid booking payload")]
        public void GivenIHaveAValidBookingPayload()
        {
            _payload = new BookingPayload();
        }

        [When(@"I send POST request to ""(.*)""")]
        public async Task WhenISendPOSTRequest(string endpoint)
        {
            await _client.SendPostRequest(endpoint, _payload);
        }
    }
}
