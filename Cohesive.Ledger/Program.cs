
// 1. Start the server setup
var builder = WebApplication.CreateBuilder(args);

// 2. Register Services -> What tools does my app have?
builder.AddServiceDefaults();
    // Add services to the container.
builder.Services.AddProblemDetails();
    // Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

// 3. Lock the container and create the actual application
var app = builder.Build();


// 4. FROM HERE ON -> describe how requests are handled, not which services exist. Every incoming request passes through these in the order they're written

app.UseExceptionHandler(); // 4a. Saftey Net -> If anything throws an exception, catch it and turn it into a ProblemDetails error response isntad of a crash or leak

if (app.Environment.IsDevelopment()) // ...Serves the OpenAPI JSON Endpoint documentation locally only, does not get generated if in production
{
    app.MapOpenApi();
}

if (!app.Environment.IsDevelopment()) // ...Enforces HTTPS in browsers by sending the HSTS header
{

    app.UseHsts();
}

app.UseHttpsRedirection(); // ...Redirects all HTTP requests to HTTPS


app.MapDefaultEndpoints(); // 4b. Add the default endpoints such as /health or /alive from ServiceDefaults

app.UseFileServer(); // 4c. Serve static files (HTML JS CSS) from a wwwroot folder. When publus
/* 
 * When published:
 * The AppHost line server.PublishWithContainerFiles(webfrontend, "wwwroot") copies the built React app into wwwroot
 * app.UseFileServer() serves the copied files afterwards 
 * !!! Keep it: without it, the published app would have no frontend. (Later the gateway will take over this job.)
 */

// 5. Start the web server
app.Run();
