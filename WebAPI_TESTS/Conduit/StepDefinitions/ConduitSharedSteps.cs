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
    public class ConduitSharedSteps
    {
        private readonly ConduitApiClient _client;

        public ConduitSharedSteps(ConduitApiClient client)
        {
            _client = client;
        }

        [Given(@"I am a registered Conduit user")]
        public async Task RegisterUser()
        {
            await _client.RegisterRandomUserAsync();
            _client.Token.Should().NotBeNull();
        }

        [Given(@"I have a valid article payload")]
        public void ValidPayload() { }

        [Given(@"I have created an article")]
        public async Task GivenIHaveCreatedAnArticle()
        {
            await _client.CreateArticleAsync(
                "Initial article title",
                "Initial description",
                "Initial body"
            );

            _client.LastArticleSlug.Should().NotBeNull("Article must exist before GET/PUT/DELETE.");
        }

        [Then(@"the Conduit response status code should be (.*)")]
        public void StatusShouldBe(int expectedStatus)
        {
            ((int)_client.Response!.StatusCode).Should().Be(expectedStatus);
        }

        [Then(@"the Conduit response should contain ""(.*)""")]
        public void ResponseShouldContain(string field)
        {
            _client.Response!.Content!.Should().Contain(field);
        }

        [Then(@"the Conduit token should be saved")]
        public void ThenTokenShouldBeSaved()
        {
            _client.Token.Should().NotBeNull();
        }
    }
}
