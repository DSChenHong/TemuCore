using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using RestSharp;
using System;
using System.Net;
using System.Threading.Tasks;
using TemuCore3.Domain.Entities;
using TemuCore3.Exceptions;
using TemuCore3.FaultHanding;
using TemuCore3.Common;
using System.Text;
using System.Collections.Generic;
using Org.BouncyCastle.Asn1.Crmf;

namespace TemuCore3
{
    public abstract class ClientBase
    {
        //配置
        public readonly Configuration Configuration;

        public static readonly JsonSerializerSettings SerializerSettings;


        public ILogger ApiStateLogger = new LoggerFactory().CreateLogger("TemuCore3 Api State");

        public RetryPolicy RetryPolicy = RetryPolicy.RetryOnApiLimit;

        public int ApiLimitRemaining { get; set; }

        public int LimitResetSeconds { get; set; }

        public int ApiLimit
        {
            get
            {
                return Configuration.ApiLimit;
            }
            set
            {
                Configuration.ApiLimit = value;
            }
        }

        protected string BaseResource { get; set; } = "";

        //注入配置
        public ClientBase(Configuration configuration)
        {
            if (configuration == null)
            {
                throw new ArgumentNullException("configuration");
            }

            Configuration = configuration;
            LimitResetSeconds = 60;
            ApiLimitRemaining = Configuration.ApiLimit;
        }


        //Get
        //protected async Task<TResponse> GetDataAsync<TRequest, TResponse>(TRequest data)
        //{
        //    return (await RetryPolicy.ExecuteAction(delegate
        //    {
        //        RestRequest restRequest = new RestRequest(Method.GET);
        //        string text = JsonConvert.SerializeObject(data, SerializerSettings);
        //        if (data != null)
        //        {
        //            restRequest.AddObject(data);
        //        }

        //        return ExecuteRequest<TResponse>(restRequest);
        //    }).ConfigureAwait(continueOnCapturedContext: false)).Data;
        //}


        //Post
        protected async Task<TResponse> PostDataAsync<TRequest, TResponse>(Dictionary<string, string> para)
        {
            return (await RetryPolicy.ExecuteAction(delegate
            {
                RestRequest restRequest = new RestRequest(Method.POST);
                //string text = JsonConvert.SerializeObject(para, SerializerSettings);
                //if (data != null)
                //{
                //    restRequest.AddJsonBody(data);
                //}

                return ExecuteRequest<TRequest, TResponse>(para, restRequest);
            }).ConfigureAwait(continueOnCapturedContext: false)).Data;
        }



        /// <summary>
        /// 发送请求
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="request"></param>
        /// <param name="isGetToken"></param>
        /// <returns></returns>
        private async Task<IRestResponse<T>> ExecuteRequest<TRequest, T>(Dictionary<string, string> parameters, RestRequest request)
        {
            try
            {
                _ = DateTime.UtcNow;
                RestClient client = new RestClient(Configuration.BaseUri + BaseResource);
                //if (isGetToken == false)
                //{
                //    //当前时间戳
                //    long timestamp = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();
                //    //签名
                //    var signature = ApiSignDemoUtil.GetSignature(Configuration.AppId, Configuration.secretKey, BaseResource, timestamp.ToString());
                //    //授权head头部分
                //    request.AddHeader("content-type", "application/json");
                //    request.AddHeader("x-lt-openKeyId", Configuration.openKeyId);
                //    request.AddHeader("x-lt-timestamp", timestamp.ToString());
                //    request.AddHeader("x-lt-signature", signature);
                //}

                //固定的键值对
                //授权
                var appKey = Configuration.AppKey;
                var app_secret = Configuration.AppSecret;
                var accessToken = Configuration.AccessToken;
                var timestamp = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();

                parameters.Add("data_type", "JSON");
                parameters.Add("access_token", accessToken);
                parameters.Add("app_key", appKey);
                parameters.Add("timestamp", timestamp.ToString());

                //获取签名
                var sign = ApiSignDemoUtil.GetSignature(parameters, app_secret);
                parameters.Add("sign", sign);

                var requestJson = JsonConvert.SerializeObject(parameters);
                request.AddJsonBody(requestJson);
                IRestResponse httpResponse = client.Execute(request);
                NLogHelper.Debug(string.Concat(str3: ((request.Body == null) ? "" : request.Body!.Value)?.ToString(), str0: "Request Url:", str1: client.BaseUrl?.ToString(), str2: "\nRequest Body:"));
                string headerString = "";
                foreach (Parameter header in httpResponse.Headers)
                {
                    headerString += $"{header.Name}: {header.Value}\n";
                }

                string json = httpResponse.Content;
                ApiStateLogger.LogDebug(headerString + json);
                Console.WriteLine(headerString);
                Console.WriteLine(json);
                NLogHelper.Debug("Response Result:" + headerString + json);
                if (!httpResponse.IsSuccessful)
                {
                    object body = ((request.Body == null) ? "" : request.Body!.Value);
                    Console.WriteLine($"Body:{body}");
                    Console.WriteLine("Method:Method");
                    Console.WriteLine($"Url:{client.BaseUrl}");
                }

                T responseData = JsonConvert.DeserializeObject<T>(json, SerializerSettings);
                return new RestResponse<T>
                {
                    Data = responseData
                };
            }
            catch (Exception)
            {
                throw;
            }
        }



        private void handleFailedResponse(IRestResponse response)
        {
            switch (response.StatusCode)
            {
                case HttpStatusCode.BadRequest:
                    throw new BadRequestException(response.ErrorMessage, response);
                case HttpStatusCode.Unauthorized:
                    throw new NotAuthorizedException(response.ErrorMessage, response);
                case HttpStatusCode.NotFound:
                    throw new NotFoundException(response.ErrorMessage, response);
                case HttpStatusCode.MethodNotAllowed:
                    throw new MethodNotAllowedException(response.ErrorMessage, response);
                case HttpStatusCode.TooManyRequests:
                    throw new ApiLimitReachedException($"{response.ErrorMessage}\nThere are {LimitResetSeconds} seconds remaning until a request reset.", response, ApiLimitRemaining, LimitResetSeconds);
                case HttpStatusCode.InternalServerError:
                    {
                        string content = response.Content;
                        throw new InternalServerErrorException("TemuCore3 Error " + content, response);
                    }
                default:
                    throw new InternalServerErrorException($"TemuCore3 Error {response.StatusCode}", response);
            }
        }
    }

}
