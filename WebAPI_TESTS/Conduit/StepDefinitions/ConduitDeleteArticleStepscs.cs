using FluentAssertions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WebAPI_TESTS.ReqRes.Client;

namespace WebAPI_TESTS.Conduit.StepDefinitions
{
    [Binding]
    public class ConduitDeleteArticleSteps
    {
        private readonly ConduitApiClient _client;

        public ConduitDeleteArticleSteps(ConduitApiClient client)
        {
            _client = client;
        }

        [When(@"I delete the article in Conduit")]
        public async Task WhenIDeleteTheArticleInConduit()
        {
            await _client.DeleteArticleAsync();
        }
    }
}
