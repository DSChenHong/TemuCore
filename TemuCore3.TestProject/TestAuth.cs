using System;
using System.Collections.Generic;
using System.Runtime.ConstrainedExecution;
using System.Text;
using TemuCore3.Common;
using Xunit;

namespace TemuCore3.TestProject
{
    public class TestAuth : TestBase
    {
        [Fact]
        public async void TestToken()
        {
            //授权
            var appKey = "demo-47bc45cf1fe222c257a25e7244a";
            var app_secret = "bff7ffe9b4b75aa0f590460b850fa654466c6d15";
            var accessToken = "iqetatm39bfvdmxm2897aql4b9vvtqs5pdwunn0ok6mj24dl24oukgxa";
            var type = "bg.order.list.get";
            var timestamp = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();

            //业务代码
            Dictionary<string, string> parameters = new Dictionary<string, string>();
            parameters.Add("pageSize", "1");
            parameters.Add("pageNumber", "1");
            parameters.Add("parentOrderStatus", "0");

            //固定的键值对
            parameters.Add("data_type", "JSON");
            parameters.Add("access_token", accessToken);
            parameters.Add("app_key", appKey);
            parameters.Add("timestamp", timestamp.ToString());
            parameters.Add("type", type);

            var sign = ApiSignDemoUtil.GetSignature(parameters, app_secret);


            Assert.NotNull("");
        }


    }
}
