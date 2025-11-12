using CalendarApi.Data;
using CalendarApi.Interfaces;
using CalendarApi.Models;
using Microsoft.AspNetCore.Mvc;


var builder = WebApplication.CreateBuilder(args);
// --- 1. SERVICE REGISTRATION (Dependency Injection) ---
// Register the MockEventRepository to be used whenever IEventRepository is requested.
builder.Services.AddSingleton<IEventRepository, MockEventRepository>();
// Add services to the container.
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

// --- 2. API ENDPOINTS for Events (CRUD) ---

// Map a group for all Event related endpoints for cleaner routing
var eventsApi = app.MapGroup("/events");

// C: Create a new Event (POST /events)
eventsApi.MapPost("/", (IEventRepository repo, Event newEvent) =>
{
    var addedEvent = repo.Add(newEvent);
    // Returns 201 Created status and the URI for the new resource
    return Results.Created($"/events/{addedEvent.Id}", addedEvent);
})
.WithName("CreateEvent")
.WithOpenApi();
// R: Get all Events (GET /events)
eventsApi.MapGet("/", (IEventRepository repo) =>
{
    return Results.Ok(repo.GetAll());
})
.WithName("GetAllEvents")
.WithOpenApi();

// R: Get a single Event by ID (GET /events/{id})
eventsApi.MapGet("/{id:int}", (IEventRepository repo, int id) =>
{
    var eventItem = repo.GetById(id);
    return eventItem is not null ? Results.Ok(eventItem) : Results.NotFound();
})
.WithName("GetEventById")
.WithOpenApi();

// R: Get Events by Date Range (GET /events/range?start={...}&end={...})
eventsApi.MapGet("/range", ([FromServices] IEventRepository repo, [FromQuery] DateTime start, [FromQuery] DateTime end) =>
{
    var eventsInRange = repo.GetEventsByRange(start, end);
    return Results.Ok(eventsInRange);
})
.WithName("GetEventsByRange")
.WithOpenApi();

// U: Update an existing Event (PUT /events/{id})
eventsApi.MapPut("/{id:int}", (IEventRepository repo, int id, Event updatedEvent) =>
{
    if (id != updatedEvent.Id)
    {
        return Results.BadRequest(new { error = "ID in the route does not match ID in the body." });
    }

    var result = repo.Update(updatedEvent);
    return result is not null ? Results.Ok(result) : Results.NotFound();
})
.WithName("UpdateEvent")
.WithOpenApi();

// D: Delete an Event by ID (DELETE /events/{id})
eventsApi.MapDelete("/{id:int}", (IEventRepository repo, int id) =>
{
    var success = repo.Delete(id);
    return success ? Results.NoContent() : Results.NotFound();
})
.WithName("DeleteEvent")
.WithOpenApi();

app.Run();

