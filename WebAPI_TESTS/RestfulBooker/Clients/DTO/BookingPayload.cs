using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WebAPI_TESTS.RestfulBooker.Clients.DTO
{
    public class BookingPayload
    {
        public string firstname { get; set; } = "Test";
        public string lastname { get; set; } = "User";
        public int totalprice { get; set; } = 150;
        public bool depositpaid { get; set; } = true;
        public BookingDates bookingdates { get; set; } = new();
        public string additionalneeds { get; set; } = "Breakfast";
    }

    public class BookingDates
    {
        public string checkin { get; set; } = "2023-10-01";
        public string checkout { get; set; } = "2023-10-05";
    }
}
