using JobListingsAPI.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace JobListingsAPI.Filters
{
    public class ValidateJobFilter : IActionFilter
    {
        // OnActionExecuting — بتشتغل قبل ما الـ action method تتنفذ
        public void OnActionExecuting(ActionExecutingContext context)
        {
            // بنجيب الـ JobListing object من الـ action arguments
            var job = context.ActionArguments.Values
                             .OfType<JobListing>()
                             .FirstOrDefault();

            if (job == null)
            {
                context.Result = new BadRequestObjectResult("Invalid request body.");
                return;
            }

            // Validation rules من الـ task بالظبط
            if (string.IsNullOrWhiteSpace(job.Title) ||
                string.IsNullOrWhiteSpace(job.Company) ||
                job.Salary <= 0)
            {
                context.Result = new BadRequestObjectResult(
                    "Title and Company are required. Salary must be positive."
                );
            }
        }

        // OnActionExecuted — بتشتغل بعد الـ action (مش محتاجينها هنا)
        public void OnActionExecuted(ActionExecutedContext context) { }
    }
}