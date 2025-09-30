using System;
using System.Collections.Generic;
using System.Text;

namespace TemuCore3.Domain.Entities.Order.OrderDetail
{

    public class OrderDetailEntity
    {
        public Result result { get; set; }
        public bool success { get; set; }
        public string requestId { get; set; }
        public int errorCode { get; set; }
        public string errorMsg { get; set; }
    }

    public class Result
    {
        public Result1 result { get; set; }
        public bool success { get; set; }
        public int errorCode { get; set; }
        public long serverTime { get; set; }
        public string errorMsg { get; set; }
    }

    public class Result1
    {
        public Parentordermap parentOrderMap { get; set; }
        public Orderlist[] orderList { get; set; }
    }

    public class Parentordermap
    {
        public int regionId { get; set; }
        public string parentOrderSn { get; set; }
        public object parentShippingTime { get; set; }
        public int siteId { get; set; }
        public int expectShipLatestTime { get; set; }
        public int parentOrderStatus { get; set; }
        public int parentOrderTime { get; set; }
    }

    public class Orderlist
    {
        public int quantity { get; set; }
        public string orderSn { get; set; }
        public long goodsId { get; set; }
        public int orderStatus { get; set; }
        public string thumbUrl { get; set; }
        public string goodsName { get; set; }
        public string spec { get; set; }
        public long skuId { get; set; }
        public Productlist[] productList { get; set; }
    }

    public class Productlist
    {
        public long productSkuId { get; set; }
        public int soldFactor { get; set; }
        public string extCode { get; set; }
        public int productId { get; set; }
    }


}
