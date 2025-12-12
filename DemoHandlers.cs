using MetaProgrammingDemo.Attributes;

namespace MetaProgrammingDemo
{
    public static class DemoHandlers
    {
        [ApiEndpoint("/hello", HttpVerb.GET)]
        public static IResult Hello() => Results.Ok("Hello from meta-programming!");

        [ApiEndpoint("/add/{a}/{b}", HttpVerb.GET)]
        public static IResult Add(int a, int b) => Results.Ok(a + b);

        [ApiEndpoint("/time", HttpVerb.GET)]
        public static IResult Time() => Results.Ok(DateTime.Now);
    }

}
