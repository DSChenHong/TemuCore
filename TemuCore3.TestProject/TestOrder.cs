using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using TemuCore3.Common;
using TemuCore3.Domain.Args;
using TemuCore3.Domain.Args.Order;
using TemuCore3.Domain.Entities;
using Xunit;

namespace TemuCore3.TestProject
{
    public class TestOrder : TestBase
    {
        [Fact]
        public async void TestGetList()
        {
            OrderListArg arg = new OrderListArg();
            var pageNumber = "1";
            var pageSize = "1";
            var parentOrderStatus = "0";
            arg.pageNumber = 1;
            arg.pageSize = 1;
            arg.parentOrderStatus = 0;
            arg.createAfter = DateTimeOffset.UtcNow.AddDays(-1).ToUnixTimeMilliseconds(); 

            var rs = await Client.Order.GetListAsync(arg);
            //var e = rs.info.orderList.Where(x => x.orderNo == "GSUNLK29Q004H85").FirstOrDefault();
            Assert.NotNull(rs);
        }




        [Fact]
        public async void TestGetDetails()
        {
            var rs = await Client.Order.GetOrderDetailsAsync("PO-211-16455199320951486");
            Assert.NotNull(rs);
        }




        [Fact]
        public async void TestAddress()
        {
            var rs = await Client.Order.GetAddressAsync("PO-211-16455199320951486");
            Assert.NotNull(rs);
        }



        //[Fact]
        //public async void GetTrueToken()
        //{
        //    //string query = "?limit=200&hasMoreElements=true&soIndex=5101&poIndex=200&partnerId=10000011519&sellerId=11525&createdStartDate=2022-01-01&createdEndDate=2022-08-24T06:13:41.945Z&shipNodeType=WFSFulfilled";            
        //    //var rs = await Client.Order.GetListAsync(query);
        //    //Assert.NotNull(rs);


        //    var appId = "1103746694802A896B2CE1D60C52C";
        //    var appSecretKey = "41124CFB0D1B49AB8DCA02A39326A2B7";
        //    string tempToken = "b5bef362-2ba0-4591-ad89-34733dcee69d";

        //    var restoken = ApiSignDemoUtil.GetByTokenMock(appId, appSecretKey, tempToken);



        //    var sig = restoken.info.secretKey;
        //    var secretKey = AESTools.Decrypt(sig, appSecretKey);
        //    Assert.NotNull("");
        //}




    }
}
