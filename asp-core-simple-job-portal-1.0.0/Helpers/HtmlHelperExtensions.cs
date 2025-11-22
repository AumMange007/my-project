using Microsoft.AspNetCore.Mvc.ViewFeatures.Internal;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using Microsoft.AspNetCore.Mvc.Rendering;
using System;
using System.Linq.Expressions;

namespace JobPortal.Helpers
{
    public static class HtmlHelperExtensions
    {
        public static string AddClassIfPropertyInError<TModel, TProperty>(
            this IHtmlHelper<TModel> htmlHelper,
            Expression<Func<TModel, TProperty>> expression,
            string cssClass)
        {
            var propertyName = ExpressionHelper.GetExpressionText(expression);
            if (htmlHelper.ViewData.ModelState.TryGetValue(propertyName, out var entry))
            {
                if (entry.Errors != null && entry.Errors.Count > 0)
                    return cssClass;
            }
            return string.Empty;
        }
    }
}
