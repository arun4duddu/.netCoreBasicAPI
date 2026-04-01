using CoreBasic.Api.DTOs;
const string EndpointName = "GetGameById";


var builder = WebApplication.CreateBuilder(args);

// hosts of the application - introduce http server implementation for the application so that it listens to https requests
var app = builder.Build();
// builder pattern - allows us to configure the application and then build it
 // middleware - software that sits between the server and the application - can be used to handle requests and responses, perform authentication, logging, etc.

List<Gamedto> gamesDB = new List<Gamedto>
{
    new Gamedto(1, "The Legend of Zelda: Breath of the Wild", "Action-adventure", 59.99m, new DateOnly(2017, 3, 3)),
    new Gamedto(2, "Super Mario Odyssey", "Platformer", 59.99m, new DateOnly(2017, 10, 27)),
    new Gamedto(3, "Red Dead Redemption 2", "Action-adventure", 59.99m, new DateOnly(2018, 10, 26)),
    new Gamedto(4, "The Witcher 3: Wild Hunt", "Action RPG", 39.99m, new DateOnly(2015, 5, 19)),
    new Gamedto(5, "Minecraft", "Sandbox", 26.95m, new DateOnly(2011, 11, 18))
};  
app.MapGet("/games", () => gamesDB);


app.MapGet("/games/{id}", (int id) => gamesDB.Find(g=> g.id == id))
.WithName(EndpointName);


app.MapPost("/games", (CreateGamedto newGame) =>
{
     Gamedto game = new (
        gamesDB.Count +1,
        newGame.name,
        newGame.genre,
        newGame.price,
        newGame.releaseDate
     );

     gamesDB.Add(game);

     return Results.CreatedAtRoute(EndpointName, new {id = game.id}, game);

});

//put end point - update an existing game by id
app.MapPut("/games/{id}", (int id, UpdateGameDto updatedGame) =>
{
    var index = gamesDB.FindIndex(findindex => findindex.id == id);

     gamesDB[index] = new Gamedto(
        id,
        updatedGame.name,
        updatedGame.genre,
        updatedGame.price,
        updatedGame.releaseDate 
     );
    if(index == -1)
    {
        return Results.NotFound();
    }

return Results.NoContent();
});


// MapGet - maps a GET request to the specified path ("/") to the specified handler (the lambda function that returns "Hello World!")
// when a GET request is made to the root path ("/"), the application will respond with "Hello World!"
// we can also map other HTTP methods (POST, PUT, DELETE, etc.) and paths to different handlers as needed
// we can also add middleware to the application using the Use... methods (e.g., app.UseAuthentication(), app.UseAuthorization(), etc.) to handle authentication, authorization, logging, etc.
// we can also configure the application using the builder.Services property to add services to the dependency injection container, which can be used to inject dependencies into our handlers and middleware
// for example, we can add a service to the container like this:
// builder.Services.AddSingleton<IMyService, MyService>();
// this will register the MyService class as a singleton implementation of the IMyService interface, which can then be injected into our handlers and middleware using constructor injection or method injection
// once we have configured the application, we can call app.Run() to start the application and listen for incoming requests
// when we run the application, it will start an HTTP server and listen for incoming requests on the specified port (by default, it listens on port 5000 for HTTP and port 5001 for HTTPS)
// we can also specify the port and other settings using the builder.WebHost property, for example:
// builder.WebHost.UseUrls("http://localhost:5000", "https
//localhost:5001");
// this will configure the application to listen on both HTTP and HTTPS on the specified ports
// once the application is running, we can test it by sending a GET request to the root path ("/") using a tool like curl or Postman, and we should receive a response with "Hello World!"
// in summary, this code sets up a basic web application using ASP.NET Core, configures a single route that responds to GET requests with "Hello World!", and starts the application to listen for incoming requests.
// this is a very basic example of an ASP.NET Core application, and we can build on this foundation to create more complex applications with additional routes, middleware, services, etc.
// for more information on ASP.NET Core and how to build web applications with it, you can refer to the official documentation: https://docs.microsoft.com/en-us/aspnet/core/?view=aspnetcore-6.0
// also, you can check out the official ASP.NET Core GitHub repository for sample applications and code examples:


app.Run();
