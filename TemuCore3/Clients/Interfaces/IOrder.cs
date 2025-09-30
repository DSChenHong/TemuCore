using TemuCore3.Domain.Args;
using TemuCore3.Domain.Args.Order;
using TemuCore3.Domain.Entities;
using TemuCore3.Domain.Entities.Order;
using TemuCore3.Domain.Entities.Order.OrderDetail;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace TemuCore3.Clients.Interfaces
{
    public interface IOrder
    {
        /// <summary>
        /// 查询订单信息
        /// </summary>
        /// <param name="orderCodeArr"></param>
        /// <returns></returns>
        public  Task<OrderEntity> GetListAsync(OrderListArg order);


        /// <summary>
        /// 查询订单信息
        /// </summary>
        /// <param name="orderCodeArr"></param>
        /// <returns></returns>
        public Task<OrderDetailEntity> GetOrderDetailsAsync(string parentOrderSn);



    }
}
