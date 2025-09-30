using System;
using System.Collections.Generic;
using System.Text;

namespace TemuCore3.Domain.Entities.OrderAddress
{

    public partial class OrderAddressEntity
    {
        public int errorCode { get; set; }
        public string errorMsg { get; set; }
        public string requestId { get; set; }
        public Result result { get; set; }
        public string serverTime { get; set; }
        public bool success { get; set; }
    }

    public class Result
    {
        public string receiptName { get; set; }
        public string mobile { get; set; }
        public string regionName1 { get; set; }
        public string regionName2 { get; set; }
        public string regionName3 { get; set; }
        public string addressLine1 { get; set; }
        public string addressLine2 { get; set; }
    }


}
