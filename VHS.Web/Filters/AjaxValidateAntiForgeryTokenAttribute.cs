using System;
using System.Web.Helpers;
using System.Web.Mvc;

namespace VHS.Web.Attributes
{
    [AttributeUsage(AttributeTargets.Method | AttributeTargets.Class, AllowMultiple = false, Inherited = true)]
    public class AjaxValidateAntiForgeryTokenAttribute : FilterAttribute, IAuthorizationFilter
    {
        public void OnAuthorization(AuthorizationContext filterContext)
        {
            if (filterContext == null)
            {
                throw new ArgumentNullException("filterContext");
            }

            var httpContext = filterContext.HttpContext;
            var cookie = httpContext.Request.Cookies[AntiForgeryConfig.CookieName];

            // Buscamos el token en el Header HTTP "__RequestVerificationToken"
            var headerToken = httpContext.Request.Headers["__RequestVerificationToken"];

            AntiForgery.Validate(cookie != null ? cookie.Value : null, headerToken);
        }
    }
}