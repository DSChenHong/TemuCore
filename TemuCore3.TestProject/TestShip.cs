using System;
using System.Collections.Generic;
using System.Text;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using TemuCore3.Domain.Args;
using TemuCore3.Domain.Args.Shipment;
using TemuCore3.Domain.Entities;
using Xunit;

namespace TemuCore3.TestProject
{
    public class TestShip : TestBase
    {
        [Fact]
        public async void Shipment()
        {


            var json = @"{
	""sendType"": 1,
	""sendRequestList"": [{
		""orderSendInfoList"": [{
			""quantity"": 1,
			""orderSn"": ""211-00023968318071120"",
			""parentOrderSn"": ""PO-211-00023989289591120"",
			""goodsId"": 601099512037184,
			""skuId"": 17592186488332
		}],
		""carrierId"": 960246690,
		""trackingNumber"": ""9300000000000000000000""
	}]
}";
            var shipmentArg = JsonConvert.DeserializeObject<ShipmentArg>(json);
            var rs = await Client.Ship.CreateAsync(shipmentArg);

            Assert.NotNull(rs);
        }





    }
}
