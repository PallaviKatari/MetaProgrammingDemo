using MetaProgrammingDemo;

var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

app.MapApiEndpoints(); // Auto-register everything

app.Run();

//Endpoint Output
//GET /hello	"Hello from meta-programming!"
//GET /add/5/3	8
//GET /time	"2025-02-10T18:55:00"

//A custom attribute [ApiEndpoint]

//A handler class with methods decorated by the attribute

//A reflection-based scanner that finds these methods at runtime

//A Minimal API that automatically maps endpoints without manually writing app.MapGet()