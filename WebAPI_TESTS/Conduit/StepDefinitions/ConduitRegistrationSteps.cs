using FluentAssertions;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using WebAPI_TESTS.ReqRes.Client;

namespace WebAPI_TESTS.Conduit.StepDefinitions
{
    [Binding]
    public class ConduitRegistrationSteps
    {
        private readonly ConduitApiClient _client;

        public ConduitRegistrationSteps(ConduitApiClient client)
        {
            _client = client;
        }

        [When(@"I register a new Conduit user")]
        public async Task WhenIRegisterNewConduitUser()
        {
            await _client.RegisterRandomUserAsync();
        }
    }
}
