using MetaProgrammingDemo.Attributes;
using System.Linq.Expressions;

namespace MetaProgrammingDemo
{
    public static class EndpointMapper
    {
        public static void MapApiEndpoints(this WebApplication app)
        {
            var methods = typeof(DemoHandlers)
                .GetMethods(System.Reflection.BindingFlags.Public |
                            System.Reflection.BindingFlags.Static);

            foreach (var method in methods)
            {
                var attr = method.GetCustomAttributes(typeof(ApiEndpointAttribute), false)
                                 .FirstOrDefault() as ApiEndpointAttribute;

                if (attr == null)
                    continue;

                var parameters = method.GetParameters();

                // Create delegate automatically
                var del = method.CreateDelegate(
                    Expression.GetDelegateType(
                        parameters.Select(p => p.ParameterType)
                                  .Concat(new[] { method.ReturnType })
                                  .ToArray()
                    )
                );

                // Wire endpoints based on HTTP verb
                switch (attr.Verb)
                {
                    case HttpVerb.GET:
                        app.MapGet(attr.Route, del);
                        break;
                    case HttpVerb.POST:
                        app.MapPost(attr.Route, del);
                        break;
                }

                Console.WriteLine($"Mapped [{attr.Verb}] {attr.Route} -> {method.Name}");
            }
        }
    }

}
