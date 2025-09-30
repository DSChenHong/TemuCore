using System;
using System.Collections.Generic;
using System.Text;

namespace TemuCore3.Domain.Entities.Shipment
{
    public class ShipmentResult
    {
        public string code { get; set; }
        public string msg { get; set; }
        public Info[] info { get; set; }
    }

    public class Info
    {
        public string expressCode { get; set; }
        public string expressIdCode { get; set; }
        public long goodsId { get; set; }
        public string errorMsg { get; set; }
        public int status { get; set; }
    }

}
