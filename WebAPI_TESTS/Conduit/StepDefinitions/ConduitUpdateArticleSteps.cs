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
    public class ConduitUpdateArticleSteps
    {
        private readonly ConduitApiClient _client;

        public ConduitUpdateArticleSteps(ConduitApiClient client)
        {
            _client = client;
        }

        [When(@"I update the article title in Conduit")]
        public async Task WhenIUpdateTheArticleTitleInConduit()
        {
            await _client.UpdateArticleAsync(
                "updated-title",
                "Updated description"
            );
        }
    }
}
