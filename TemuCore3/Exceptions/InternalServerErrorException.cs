using RestSharp;
using System;
using System.Collections.Generic;
using System.Text;

namespace TemuCore3.Exceptions
{

    public class InternalServerErrorException : TemuException
    {
        public IRestResponse Response { get; set; }

        public InternalServerErrorException(string message, IRestResponse response) : base(message)
        {
            Response = response;
        }
    }
}
