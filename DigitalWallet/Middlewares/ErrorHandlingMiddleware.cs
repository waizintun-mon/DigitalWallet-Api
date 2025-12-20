
using Serilog;

namespace DigitalWallet.Middlewares
{
    public class ErrorHandlingMiddleware : IMiddleware
    {
        public async Task InvokeAsync(HttpContext context, RequestDelegate next)
        {
            try
            {
                await next.Invoke(context); 
            } 
            catch (Exception ex)
            {
                Log.Logger.Error(ex, ex.Message);  
                context.Response.StatusCode = 500;
              await  context.Response.WriteAsync("Something went wrong. Please try again later.");
            }
        }
    }
}
