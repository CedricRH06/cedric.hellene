using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using ProjectSetup.Shared.Modules.Common.Domain.ViewModels;

namespace ProjectSetup.Shared.Modules.Common.Extensions.Filter
{
    /// <summary>Global filter: returns a 400 ApiResponse envelope when the model state is invalid.</summary>
    public class ValidateModelAttribute : ActionFilterAttribute
    {
        public override void OnActionExecuting(ActionExecutingContext context)
        {
            if (!context.ModelState.IsValid)
            {
                var http = context.HttpContext;
                context.Result = new BadRequestObjectResult(
                    ApiResponse.FailValidation(context.ModelState, 400, http.Request.Path.Value, http.TraceIdentifier));
                return;
            }
            base.OnActionExecuting(context);
        }
    }
}
