using System;
using System.Collections.Generic;
using System.Text;

namespace TemuCore3.Domain.Entities.Companies
{
    public class CompaniesEntity
    {
        public int errorCode { get; set; }
        public string errorMsg { get; set; }
        public string requestId { get; set; }
        public Result[] result { get; set; }
        public bool success { get; set; }
    }

    public class Result
    {
        public int logisticsServiceProviderId { get; set; }
        public string logisticsServiceProviderName { get; set; }
        public string logisticsBrandName { get; set; }
    }

}
