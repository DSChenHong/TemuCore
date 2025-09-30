using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using Microsoft.AspNetCore.Http;
using Newtonsoft.Json;
using Org.BouncyCastle.Crypto;
using Org.BouncyCastle.Crypto.Parameters;
using Org.BouncyCastle.Security;
using RestSharp;
using TemuCore3.Domain.Entities;
using TemuCore3.Domain.Entities.Token;


namespace TemuCore3.Common
{
    public class ApiSignDemoUtil
    {
        /// <summary>
        /// 直接获取签名
        /// </summary>
        /// <param name="openKey"></param>
        /// <param name="appSecret">用于最终签名的app_secret</param>
        /// <param name="urlPath"></param>
        /// <param name="timestamp"></param>
        /// <returns></returns>
        public static string GetSignature(Dictionary<string, string> parameters,  string appSecret)
        {
            //// 示例中的参数列表
            //parameters = new Dictionary<string, string>
            //{
            //{ "access_token", "2nifvmpyymvypwmcms5ct4uqqudrwgpmzbcnmkt1jzjkuaf3x56iixym" },
            //{ "app_key", "f9d5cc9313893a20d5aa85c654e8f503" },
            //{ "data_type", "JSON" },
            //{ "sendRequestList", "[{\"orderSendInfoList\":[{\"quantity\":1,\"orderSn\":\"211-21905473070712792\",\"parentOrderSn\":\"PO-211-21905452099192792\",\"goodsId\":601099548666279,\"skuId\":17592352673534}],\"carrierId\":\"699272611\",\"trackingNumber\":\"270324232756\"}]" },
            //{ "sendType", "0" },
            //{ "timestamp", "1711009072" },
            //{ "type", "bg.logistics.shipment.confirm" }
            //};
            //appSecret = "c7e0a1a63542be4de3cb5488f9fba8149e8fc290";




            // 按照ASCII升序排序并拼接参数
            var sortedParameters = parameters.OrderBy(kvp => kvp.Key, StringComparer.Ordinal);
            StringBuilder sb = new StringBuilder();
            foreach (var kvp in sortedParameters)
            {
                sb.Append(kvp.Key).Append(kvp.Value);
            }

            // 拼接app_secret
            string signingString = $"{appSecret}{sb.ToString()}{appSecret}";

            // 使用MD5加密并转换为大写
            MD5 md5 = MD5.Create();
            byte[] inputBytes = Encoding.ASCII.GetBytes(signingString);
            byte[] hashBytes = md5.ComputeHash(inputBytes);
            StringBuilder hex = new StringBuilder(hashBytes.Length * 2);
            foreach (byte b in hashBytes)
            {
                hex.AppendFormat("{0:x2}", b);
            }

            return hex.ToString().ToUpper();
        }


    }

}
