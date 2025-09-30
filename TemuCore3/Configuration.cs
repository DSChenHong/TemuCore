using TemuCore3.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace TemuCore3
{
    public class Configuration
    {
#if DEBUG
        public string BaseUri = "https://openapi-b-us.temu.com/openapi/router";
#else
       public string BaseUri = "https://openapi-b-us.temu.com/openapi/router";
#endif

        public bool FromCache { get; set; } = true;

        public string AppKey { get; set; }
        public string AppSecret { get; set; }

        //请求接口使用到
        public string AccessToken { get; set; }



        /// <summary>
        ///  token 缓存键
        /// </summary>
        public string Cache_Key_Temu_Token { get; set; }


        public int ApiLimit { get; set; }
        public int RecordsPerPage { get; set; }

        //public string RedisConn { get; set; }

        public Configuration()
        {
            ApiLimit = 10;
            RecordsPerPage = 20;
        }


    }

}
