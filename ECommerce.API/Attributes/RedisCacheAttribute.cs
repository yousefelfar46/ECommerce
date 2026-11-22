using ECommerce.Application.Contracts;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using System.Text;

namespace Ecommerce.API.Attributes
{
    public class RedisCacheAttribute : ActionFilterAttribute
    {
        private readonly int _durationInSec;

        public RedisCacheAttribute(int durationInSec = 60)
        {
            _durationInSec = durationInSec;
        }
        public override async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
        {
            //Get Cache Service Container

            var cacheService = context.HttpContext.RequestServices.GetRequiredService<ICacheService>();
            var cacheKey = CreateCacheKey(context.HttpContext.Request);

            var data = await cacheService.GetDataAsync(cacheKey);
            //If Data Exist In Cache => Get Data From Cache  + Skip Endpoint

            if (!string.IsNullOrWhiteSpace(data))
            {
                context.Result = new ContentResult()
                {
                    Content = data,
                    ContentType = "application/json",
                    StatusCode = StatusCodes.Status200OK
                };
                return;
            }
            //If Data Not Exist In Cache => Execute Endpoint + Store Result In Cache (Ok Result Only)

            var executedContext = await next.Invoke();

            if (executedContext.Result is OkObjectResult { Value: not null } ok)
            {
                await cacheService.SetDataAsync(cacheKey, ok.Value, TimeSpan.FromSeconds(_durationInSec));
            }
        }

        ///http://localhost:7083/api/Products ? sort = 1
        ///http://localhost:7083/api/Products ? searchValue = White & sort = 1
        ///http://localhost:7083/api/Products ? sort = 1 & typeId = 1
        ///http://localhost:7083/api/Products ?  typeId = 1 & sort = 1 

        private static string CreateCacheKey(HttpRequest request)
        {
            var key = new StringBuilder();
            key.Append(request.Path);


            if (request.Query.Any())
            {
                key.Append('?');
                foreach (var (k, v) in request.Query.OrderBy(x => x.Key))
                {
                    key.Append(k).Append("=").Append(v).Append('&');
                }

            }

            return key.ToString();

        }
    }

}
