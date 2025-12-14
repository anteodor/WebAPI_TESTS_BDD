using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using FluentAssertions;
using WebAPI_TESTS.ReqRes.Client;

namespace WebAPI_TESTS.Conduit.StepDefinitions
{
    [Binding]
    public class ConduitGetArticleSteps
    {
        private readonly ConduitApiClient _client;

        public ConduitGetArticleSteps(ConduitApiClient client)
        {
            _client = client;
        }

        [When(@"I get this article by slug from Conduit")]
        public async Task WhenIGetThisArticleBySlug()
        {
            await _client.GetArticleAsync();
        }
    }
}
