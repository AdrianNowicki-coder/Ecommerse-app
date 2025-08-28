using System;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;

using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Linq;

public class HasCorrectRole : Attribute, IPageFilter
{
    private readonly string _sessionKey;
    private readonly string[] _requiredRole;

    public HasCorrectRole(string sessionKey, string[] requiredRole)
    {
        _sessionKey = sessionKey;
        _requiredRole = requiredRole;
    }

    public void OnPageHandlerExecuting(PageHandlerExecutingContext context)
    {
        var httpContext = context.HttpContext;

        if (!httpContext.Session.Keys.Contains(_sessionKey))
        {
            context.Result = new RedirectToPageResult("/Error403");
            return;
        }

        var role = context.HttpContext.Session.GetString("Role");

        if (!_requiredRole.Contains(role))
        {
            context.Result = new RedirectToPageResult("/Error403");
            return;
        }
    }

    public void OnPageHandlerExecuted(PageHandlerExecutedContext context) { }

    public void OnPageHandlerSelected(PageHandlerSelectedContext context) { }
}
