using System;
using System.Collections.Generic;
using System.Text;

namespace TemuCore3.Domain.Args.Shipment
{
    public class ShipmentArg
    {
        /// <summary>
        /// 发货类型：0-单个运单发货 1-拆成多个运单发货 2-合并发货
        /// </summary>
        public int sendType { get; set; }
        public Sendrequestlist[] sendRequestList { get; set; }
    }

    public class Sendrequestlist
    {
        public Ordersendinfolist[] orderSendInfoList { get; set; }
        public int carrierId { get; set; }
        public string trackingNumber { get; set; }
    }

    public class Ordersendinfolist
    {
        public int quantity { get; set; }
        public string orderSn { get; set; }
        public string parentOrderSn { get; set; }
        public long goodsId { get; set; }
        public long skuId { get; set; }
    }

}
