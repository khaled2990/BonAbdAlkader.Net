using DomainLayer.ExceptionHandel;

namespace BonAbdElkader.API.CustomMiddelWares
{
    public class CustomExceptionHandlerMiddelWare
    {
        private readonly RequestDelegate next;
        private readonly ILogger<CustomExceptionHandlerMiddelWare> logger;

        public CustomExceptionHandlerMiddelWare(RequestDelegate Next,ILogger<CustomExceptionHandlerMiddelWare> logger)
        {
            next = Next;
            this.logger = logger;
        }
        public async Task Invoke(HttpContext httpContext)
        {
            try
            {
                await next.Invoke(httpContext);
                if (httpContext.Response.StatusCode == StatusCodes.Status404NotFound)
                {
                    var message = new ErrorMessage
                    {
                        StatusCode = StatusCodes.Status404NotFound,
                        Message = $"EndPoint {httpContext.Request.Path} is Not Found"
                    };
                    await httpContext.Response.WriteAsJsonAsync(message);
                }
            }
            catch (Exception ex)
            {
                logger.LogError(ex, ex.Message);
                httpContext.Response.StatusCode = ex switch
                {
                    NotFoundException=>StatusCodes.Status404NotFound,
                    _=>StatusCodes.Status500InternalServerError
                };
                httpContext.Response.ContentType = "application/json";
                var message = new ErrorMessage
                {
                    StatusCode = httpContext.Response.StatusCode,
                    Message = ex.Message
                };
               await httpContext.Response.WriteAsJsonAsync(message);
            }
        }
    }
}
