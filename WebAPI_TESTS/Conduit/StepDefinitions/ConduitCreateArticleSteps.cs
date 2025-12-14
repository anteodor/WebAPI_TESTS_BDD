using FluentAssertions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using WebAPI_TESTS.ReqRes.Client;

namespace WebAPI_TESTS.Conduit.StepDefinitions
{
    [Binding]
    public class ConduitCreateArticleSteps
    {
        private readonly ConduitApiClient _client;

        public ConduitCreateArticleSteps(ConduitApiClient client)
        {
            _client = client;
        }

        private string _title = "API test title";
        private string _description = "Created via BDD test";
        private string _body = "Article body text";

        [When(@"I create the article in Conduit")]
        public async Task WhenCreateArticle()
        {
            await _client.CreateArticleAsync(_title, _description, _body);
        }
    }
}
