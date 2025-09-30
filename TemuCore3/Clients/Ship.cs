using TemuCore3.Clients.Interfaces;
using TemuCore3.Domain.Args;
using System;
using System.Collections.Generic;
using System.Data;
using System.Text;
using System.Threading.Tasks;
using TemuCore3.Domain.Entities;
using TemuCore3.Domain.Args.Shipment;
using TemuCore3.Domain.Entities.Shipment;
using Newtonsoft.Json;
using TemuCore3.Exceptions;

namespace TemuCore3.Clients
{
    public class Ship : ClientBase
    {
        private const string RESOURCE = "v3/orders";

        public Ship(Configuration configuration)
            : base(configuration)
        {
        }

        /// <summary>
        /// 获取订单
        /// </summary>
        /// <param name="orderArg"></param>
        /// <returns></returns>
        public async Task<ShipmentResult> CreateAsync(ShipmentArg arg = null)
        {
            try
            {
                if (arg.sendRequestList == null || arg.sendType == null)
                {
                    throw new Exception($"发货接口：缺少必要参数");
                }
                //业务代码
                Dictionary<string, string> dic = new Dictionary<string, string>();
                dic.Add("type", "bg.logistics.shipment.confirm");
                dic.Add("sendType", arg.sendType.ToString());
                dic.Add("sendRequestList", JsonConvert.SerializeObject(arg.sendRequestList));
                return await PostDataAsync<Dictionary<string, string>, ShipmentResult>(dic);
            }
            catch (Exception)
            {
                throw;
            }
        }

    }
}

