using Newtonsoft.Json;
using System.IO;
using TemuCore3;
using TemuCore3.Clients;

namespace TemuCore3.TestProject
{
    public class TestBase
    {
        protected readonly Configuration Configuration;
        protected AuthToken authToken;
        protected TemuClient Client;
        public TestBase()
        {
            authToken = new AuthToken(GetConfigurationFromFile());
            Client = new TemuClient(GetConfigurationFromFile());
        }

        protected Configuration GetConfigurationFromFile()
        {
            var rs= JsonConvert.DeserializeObject<Configuration>(File.ReadAllText("configuration.json"));
            return rs;
        }
    }

}
