using System;
using System.Collections.Generic;
using System.Text;

namespace TemuCore3.Domain.Entities.Order
{
    public class OrderEntity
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
        public int totalItemNum { get; set; }
        public Pageitem[] pageItems { get; set; }
    }

    public class Pageitem
    {
        public Parentordermap parentOrderMap { get; set; }
        public Orderlist[] orderList { get; set; }
    }

    public class Parentordermap
    {
        public int regionId { get; set; }
        public string parentOrderSn { get; set; }
        public int siteId { get; set; }
        public object parentShippingTime { get; set; }
        public int expectShipLatestTime { get; set; }
        public int parentOrderStatus { get; set; }
        public int parentOrderTime { get; set; }
    }

    public class Orderlist
    {
        public int quantity { get; set; }
        public string orderSn { get; set; }
        public long goodsId { get; set; }
        /// <summary>
        /// PENDING
        /// 1 
        /// 订单挂起中，用户支付后PO单(parentOrder)j进入pending状态，订单暂时被挂起，用户支付后存在一段时间下单冷静期，包含风控处置等订单处理时间
        ///UN_SHIPPING
        ///2
        /// 订单待发货，待发货状态下用户依然可以取消订单，需要及时监听订单取消状态及时接单
        ///CANCELED
        ///3
        /// 订单已取消，用户已经取消订单
        /// SHIPPED
        ///4
        ///订单已发货，订单已经发货完成
        ///RECEIPTED
        ///5 订单已签收
        /// </summary>
        public int orderStatus { get; set; }
        public string thumbUrl { get; set; }
        public string goodsName { get; set; }
        public long skuId { get; set; }
        public Productlist[] productList { get; set; }
        public string spec { get; set; }
    }

    public class Productlist
    {
        public long productSkuId { get; set; }
        public int soldFactor { get; set; }
        public string extCode { get; set; }
        public int productId { get; set; }
    }


}
