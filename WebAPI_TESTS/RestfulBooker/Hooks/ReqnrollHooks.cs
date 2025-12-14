using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WebAPI_TESTS.RestfulBooker.Clients;

namespace WebAPI_TESTS.RestfulBooker.Hooks
{
    [Binding]
    public class ReqnrollHooks
    {
        private readonly ScenarioContext _context;

        public ReqnrollHooks(ScenarioContext context)
        {
            _context = context;
        }

        [BeforeScenario]
        public void Setup()
        {
            _context.ScenarioContainer.RegisterInstanceAs(new RestApiClient("https://restful-booker.herokuapp.com"));
        }
    }
}
