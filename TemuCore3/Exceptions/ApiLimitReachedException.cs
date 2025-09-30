using RestSharp;
using System;
using System.Collections.Generic;
using System.Text;

namespace TemuCore3.Exceptions
{
    public class ApiLimitReachedException : TemuException
    {
        public IRestResponse Response { get; set; }
        public int ApiLimit { get; set; }
        public int RemainingSecondsBeforeReset { get; set; }

        public ApiLimitReachedException() { }

        public ApiLimitReachedException(string message, IRestResponse response, int apiLimit, int secondsRemaining) : base(message)
        {
            Response = response;
            ApiLimit = apiLimit;
            RemainingSecondsBeforeReset = secondsRemaining;
        }
    }

}
