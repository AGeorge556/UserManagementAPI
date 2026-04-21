var builder = WebApplication.CreateBuilder(args);

builder.Services.AddSingleton<UserRepository>();

var app = builder.Build();

// Middleware pipeline — ORDER MATTERS
app.UseMiddleware<ErrorHandlingMiddleware>();
app.UseMiddleware<AuthenticationMiddleware>();
app.UseMiddleware<RequestLoggingMiddleware>();

app.UseHttpsRedirection();

// GET all users
app.MapGet("/users", (UserRepository repo) =>
    Results.Ok(repo.GetAll()));

// GET user by ID
app.MapGet("/users/{id:int}", (int id, UserRepository repo) =>
{
    var user = repo.GetById(id);
    return user is not null ? Results.Ok(user) : Results.NotFound(new { message = "User not found" });
});

// POST create user
app.MapPost("/users", (User user, UserRepository repo) =>
{
    if (string.IsNullOrWhiteSpace(user.Name))
        return Results.BadRequest("Name is required");

    if (string.IsNullOrWhiteSpace(user.Email) || !user.Email.Contains("@"))
        return Results.BadRequest("Valid email is required");

    var created = repo.Add(user);
    return Results.Created($"/users/{created.Id}", created);
});

// PUT update user
app.MapPut("/users/{id:int}", (int id, User updatedUser, UserRepository repo) =>
{
    if (string.IsNullOrWhiteSpace(updatedUser.Name))
        return Results.BadRequest("Name is required");

    if (string.IsNullOrWhiteSpace(updatedUser.Email) || !updatedUser.Email.Contains("@"))
        return Results.BadRequest("Valid email is required");

    var user = repo.Update(id, updatedUser);
    return user is not null ? Results.Ok(user) : Results.NotFound(new { message = "User not found" });
});

// DELETE user
app.MapDelete("/users/{id:int}", (int id, UserRepository repo) =>
{
    var deleted = repo.Delete(id);
    return deleted ? Results.NoContent() : Results.NotFound(new { message = "User not found" });
});

app.Run();
