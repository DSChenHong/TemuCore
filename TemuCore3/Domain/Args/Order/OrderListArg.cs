using System;
using System.Collections.Generic;
using System.Text;

namespace TemuCore3.Domain.Args.Order
{
    public class OrderListArg
    {
        /// <summary>
        /// 父单创建时间开始查询时间，格式是秒时间戳
        /// </summary>
        public long createAfter { get; set; }
        /// <summary>
        /// 父单创建时间结束查询时间，格式是秒时间戳
        /// </summary>
        public long createBefore { get; set; }
        /// <summary>
        /// ，格式是秒时间戳
        /// </summary>
        public long expectShipLatestTimeStart { get; set; }
        /// <summary>
        /// ，格式是秒时间戳
        /// </summary>
        public long expectShipLatestTimeEnd { get; set; }
        /// <summary>
        /// ，格式是秒时间戳
        /// </summary>
        public long updateAtStart { get; set; }
        /// <summary>
        /// ，格式是秒时间戳
        /// </summary>
        public long updateAtEnd { get; set; }
        /// <summary>
        /// 父单号列表，单次请求最多20个
        /// </summary>
        public List<string> parentOrderSnList { get; set; }
        /// <summary>
        /// 区域ID，美国-211
        /// </summary>
        public string regionId { get; set; } = "211";

        public int pageSize { get; set; } = 20;
        public int pageNumber { get; set; } = 1;
        /// <summary>
        /// 父单状态，默认查全部枚举值如下
        /// 0-全部
        /// 1-”PENDING“，挂起中
        /// 2-"UN_SHIPPING"，待发货
        /// 3-"CANCELED",已取消
        /// 4-"SHIPPED"，已发货
        /// 5-“RECEIPTED”,已签收
        /// 41-部分发货
        /// 51-部分签收
        /// </summary>
        public int parentOrderStatus { get; set; } = 0;
    }

}
