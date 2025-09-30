using System;
using System.Collections.Generic;
using System.Text;

namespace TemuCore3.Domain.Entities.Token
{

    public class TemuTokenEntity
    {
        public string code { get; set; }
        public string msg { get; set; }
        public Info info { get; set; }
    }

    public class Info
    {
        public string secretKey { get; set; }
        public string appid { get; set; }
        public string openKeyId { get; set; }
        public string state { get; set; }
    }


}
