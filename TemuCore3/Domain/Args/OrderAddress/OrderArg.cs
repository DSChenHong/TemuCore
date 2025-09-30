using System;
using System.Collections.Generic;
using System.Text;

namespace TemuCore3.Domain.Args.Order
{
    public class OrderAddressArg
    {
        public string orderNo { get; set; }
        public int handleType { get; set; } = 1;
    }

}
