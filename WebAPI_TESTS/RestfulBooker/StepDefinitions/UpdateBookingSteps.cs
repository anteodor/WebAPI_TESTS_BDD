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
    public class UpdateBookingSteps
    {
        private readonly RestApiClient _client;
        private BookingPayload _updatedBooking;

        public UpdateBookingSteps(RestApiClient client)
        {
            _client = client;
        }

        [When(@"I send PUT request to update the booking")]
        public async Task WhenISendPUTRequestToUpdateBooking()
        {
            _updatedBooking = new BookingPayload
            {
                firstname = "Updated",
                lastname = "User",
                totalprice = 200,
                depositpaid = false,
                additionalneeds = "Lunch"
            };

            var endpoint = $"/booking/{_client.LastCreatedBookingId}";
            await _client.SendPutRequest(endpoint, _updatedBooking);
        }
    }
}
