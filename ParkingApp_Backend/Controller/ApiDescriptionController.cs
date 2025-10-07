using System.Collections;
using System.Reflection;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Routing;
using ParkingApp.Config;

namespace ParkingApp.Controller;

[ApiController]
[Route("api/api-description")]
public class ApiDescriptionController : ControllerBase
{
    [HttpGet]
    [AllowAnonymous]
    public IActionResult GetApiDescription()
    {
        var controllers = Assembly.GetExecutingAssembly()
            .GetTypes()
            .Where(t => typeof(ControllerBase).IsAssignableFrom(t) && !t.IsAbstract);

        var result = new List<object>();

        foreach (var controller in controllers)
        {
            var controllerRoute = controller.GetCustomAttribute<RouteAttribute>()?.Template ?? "";

            var methods =
                controller.GetMethods(BindingFlags.Instance | BindingFlags.Public | BindingFlags.DeclaredOnly);

            foreach (var method in methods)
            {
                var httpAttr = method.GetCustomAttributes()
                    .FirstOrDefault(attr => attr is HttpMethodAttribute) as HttpMethodAttribute;

                if (httpAttr == null) continue;

                var methodRoute = httpAttr.Template ?? "";
                var httpMethod = httpAttr.HttpMethods.FirstOrDefault() ?? "GET";

                var fullRoute = CombineRoutes(controllerRoute, methodRoute);

                var parameters = method.GetParameters().Select(p => new
                {
                    name = p.Name,
                    parameterType = DescribeType(p.ParameterType),
                    source = p.GetCustomAttribute<FromBodyAttribute>() != null ? "body" :
                        p.GetCustomAttribute<FromQueryAttribute>() != null ? "query" :
                        p.GetCustomAttribute<FromRouteAttribute>() != null ? "route" :
                        "unknown"
                });

                var returnType = method.ReturnType;
                if (returnType.IsGenericType && returnType.GetGenericTypeDefinition() == typeof(Task<>))
                    returnType = returnType.GetGenericArguments()[0];

                var producesAttr = method.GetCustomAttribute<ProducesTypeAttribute>();

                result.Add(new
                {
                    controller = controller.Name,
                    method = method.Name,
                    route = "/" + fullRoute.Trim('/'),
                    httpMethod,
                    parameters,
                    returnType = producesAttr != null
                        ? DescribeType(producesAttr.Type)
                        : DescribeType(method.ReturnType)
                });
            }
        }

        return Ok(result);
    }

    private static string CombineRoutes(string controllerRoute, string methodRoute)
    {
        controllerRoute = controllerRoute?.TrimEnd('/') ?? "";
        methodRoute = methodRoute?.TrimStart('/') ?? "";

        return string.IsNullOrEmpty(methodRoute)
            ? controllerRoute
            : $"{controllerRoute}/{methodRoute}";
    }

    public static object DescribeType(Type type, HashSet<Type> visitedTypes = null)
    {
        visitedTypes ??= new HashSet<Type>();

        if (type == null)
            return "null";
        
        if (visitedTypes.Contains(type))
            return type.Name;

        visitedTypes.Add(type);
        
        if (Nullable.GetUnderlyingType(type) is Type underlyingNullable)
            return DescribeType(underlyingNullable, visitedTypes);
        
        if (type.IsPrimitive || type == typeof(string) || type == typeof(decimal) || type == typeof(DateTime))
            return type.Name;
        
        if (type.IsEnum)
        {
            return new
            {
                type = "enum",
                enumName = type.Name,
                values = Enum.GetValues(type)
                    .Cast<object>()
                    .Select(v => new
                    {
                        name = Enum.GetName(type, v),
                        value = Convert.ChangeType(v, Enum.GetUnderlyingType(type))
                    })
            };
        }
        
        if (typeof(IEnumerable).IsAssignableFrom(type) && type.IsGenericType)
        {
            var genericArg = type.GetGenericArguments().FirstOrDefault();
            return new
            {
                type = "List",
                items = DescribeType(genericArg, visitedTypes)
            };
        }
        
        var props = type
            .GetProperties(BindingFlags.Public | BindingFlags.Instance)
            .Where(p => p.GetMethod != null)
            .ToDictionary(
                p => p.Name,
                p => DescribeType(p.PropertyType, new HashSet<Type>(visitedTypes))
            );

        return new
        {
            type = type.Name,
            properties = props
        };
    }

}