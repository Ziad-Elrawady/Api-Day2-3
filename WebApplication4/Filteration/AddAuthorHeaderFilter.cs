using Microsoft.AspNetCore.Mvc.Filters;

namespace WebApplication4.Filteration
{
    public class AddAuthorHeaderFilter : ResultFilterAttribute
    {
        public override void OnResultExecuting(ResultExecutingContext context)
        {
            context.HttpContext.Response.Headers.Add("author", "Ziad Elrawady");
        }
    }
}
