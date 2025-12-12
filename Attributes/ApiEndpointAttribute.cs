namespace MetaProgrammingDemo.Attributes
{
    public enum HttpVerb { GET, POST, PUT, DELETE }

    [AttributeUsage(AttributeTargets.Method)]
    public class ApiEndpointAttribute : Attribute
    {
        public string Route { get; }
        public HttpVerb Verb { get; }

        public ApiEndpointAttribute(string route, HttpVerb verb)///Hello,GET=0
        {
            Route = route; // /hello
            Verb = verb; // GET
        }
    }

}
