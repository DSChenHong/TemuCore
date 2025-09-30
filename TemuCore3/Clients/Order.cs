using TemuCore3.Clients.Interfaces;
using System;
using System.Collections.Generic;
using System.Data;
using System.Text;
using System.Threading.Tasks;
using TemuCore3.Domain.Entities;
using TemuCore3.Domain.Entities.Order;
using TemuCore3.Domain.Args.Order;
using TemuCore3.Domain.Args;
using TemuCore3.Domain.Entities.Order.OrderDetail;
using System.Collections;
using TemuCore3.Domain.Entities.OrderAddress;
using TemuCore3.Domain.Entities.Companies;

namespace TemuCore3.Clients
{
    public class Order : ClientBase, IOrder
    {
        private const string RESOURCE = "v3/orders";

        public Order(Configuration configuration)
            : base(configuration)
        {
        }

        /// <summary>
        /// 获取订单
        /// </summary>
        /// <param name="orderArg"></param>
        /// <returns></returns>
        public async Task<OrderEntity> GetListAsync(OrderListArg orderListArg = null)
        {
            try
            {
                //业务代码
                Dictionary<string, string> dic = new Dictionary<string, string>();

                //dic.Add("pageSize", "10");
                //dic.Add("pageNumber", "1");
                //dic.Add("parentOrderStatus", "0");
                //dic.Add("type", "bg.order.list.get");
                if (orderListArg == null)
                {
                    throw new ArgumentNullException("参数不可为空");
                }

                dic.Add("pageSize", orderListArg.pageSize.ToString());
                dic.Add("pageNumber", orderListArg.pageNumber.ToString());
                dic.Add("parentOrderStatus", orderListArg.parentOrderStatus.ToString());
                if (orderListArg.createAfter != 0)
                {
                    dic.Add("createAfter", orderListArg.createAfter.ToString());
                }
                if (orderListArg.createBefore != 0)
                {
                    dic.Add("createBefore", orderListArg.createBefore.ToString());
                }
                dic.Add("type", "bg.order.list.get");


                return await PostDataAsync<Dictionary<string, string>, OrderEntity>(dic);
            }
            catch (Exception)
            {
                throw;
            }
        }





        /// <summary>
        /// 虎丘订单详细信息
        /// </summary>
        /// <param name="orderQuery"></param>
        /// <returns></returns>
        public async Task<OrderDetailEntity> GetOrderDetailsAsync(string parentOrderSn)
        {
            try
            {
                //业务代码
                Dictionary<string, string> dic = new Dictionary<string, string>();
                dic.Add("parentOrderSn", parentOrderSn);
                dic.Add("type", "bg.order.detail.get");

                return await PostDataAsync<Dictionary<string, string>, OrderDetailEntity>(dic);
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// 虎丘订单地址
        /// </summary>
        /// <param name="orderQuery"></param>
        /// <returns></returns>
        public async Task<OrderAddressEntity> GetAddressAsync(string parentOrderSn)
        {
            try
            {
                //业务代码
                Dictionary<string, string> dic = new Dictionary<string, string>();
                dic.Add("parentOrderSn", parentOrderSn);
                dic.Add("type", "bg.order.shippinginfo.get");

                return await PostDataAsync<Dictionary<string, string>, OrderAddressEntity>(dic);
            }
            catch (Exception)
            {
                throw;
            }
        }


        /// <summary>
        /// 虎丘供应商Id
        /// </summary>
        /// <param name="orderQuery">配送地址的regionId，默认传参211，含义是代表美国站点</param>
        /// <returns></returns>
        public async Task<CompaniesEntity> GetCompaniesAsync(string regionId = "211")
        {
            try
            {
                //业务代码
                Dictionary<string, string> dic = new Dictionary<string, string>();
                dic.Add("regionId", regionId); //配送地址的regionId，默认传参211，含义是代表美国站点
                dic.Add("type", "bg.logistics.companies.get");

                return await PostDataAsync<Dictionary<string, string>, CompaniesEntity>(dic);
            }
            catch (Exception)
            {
                throw;
            }
        }



    }
}

