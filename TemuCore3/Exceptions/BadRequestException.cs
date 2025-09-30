using RestSharp;
using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Text;

namespace TemuCore3.Exceptions
{
    public class BadRequestException : TemuException
    {
        public IRestResponse Response { get; set; }

        public BadRequestException(string message, IRestResponse response) : base(message)
        {
            Response = response;
        }
    }
}
