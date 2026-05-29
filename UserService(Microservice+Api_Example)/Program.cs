var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

// Простая "база данных" в памяти
var users = new List<User>
{
    new User(1, "Alice", "alice@example.com"),
    new User(2, "Bob", "bob@example.com"),
    new User(3, "Mary", "mary@example.com"),
    new User(4, "Peter", "peter@example.com"),
    new User(5, "Tim", "tim@example.com")
};

// GET /users — get all users
app.MapGet("/users", () =>
{
    return Results.Ok(users);
});

// GET /users/{id} — get a user by ID
app.MapGet("/users/{id}", (int id) =>
{
    var user = users.FirstOrDefault(u => u.Id == id);
    return user is not null ? Results.Ok(user) : Results.NotFound();
});

// POST /users — create a new user
app.MapPost("/users", (User newUser) =>
{
    users.Add(newUser);
    return Results.Created($"/users/{newUser.Id}", newUser);
});

// PUT /users/{id} — update the user
app.MapPut("/users/{id}", (int id, User updatedUser) =>
{
    var user = users.FirstOrDefault(u => u.Id == id);
    if (user is null)
        return Results.NotFound();

    users.Remove(user);
    users.Add(updatedUser);

    return Results.Ok(updatedUser);
});

// DELETE /users/{id} — delete the user
app.MapDelete("/users/{id}", (int id) =>
{
    var user = users.FirstOrDefault(u => u.Id == id);
    if (user is null)
        return Results.NotFound();

    users.Remove(user);
    return Results.NoContent();
});

app.Run();

record User(int Id, string Name, string Email);
