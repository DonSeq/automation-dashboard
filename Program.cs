using Microsoft.EntityFrameworkCore;
using Dashboard.Data;
using Dashboard.Mapping;
using Dashboard.Contracts;

var builder = WebApplication.CreateBuilder(args);

var cs = builder.Configuration.GetConnectionString("DefaultConnection");
builder.Services.AddDbContext<ApplicationDbContext>(opt =>
    opt.UseNpgsql(cs)
);

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();


var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.MapPost("/uploadResults", async (ApplicationDbContext db, TestCaseCreateDto dto, CancellationToken ct) =>
{
    var entity = TestCaseMapper.ToEntity(dto);
    db.Tests.Add(entity);
    await db.SaveChangesAsync(ct);
    return Results.Created($"/tests/{entity.Id}", TestCaseMapper.ToReadDto(entity));
})
.WithName("Upload Test Results");

// (nice-to-have) GET /tests  → list all
app.MapGet("/results", async (ApplicationDbContext db, CancellationToken ct) =>
{
    var items = await db.Tests
        .AsNoTracking()
        .OrderByDescending(t => t.Id)
        .Select(t => TestCaseMapper.ToReadDto(t))
        .ToListAsync(ct);

    return Results.Ok(items);
})
.WithName("List Test Results");

app.Run();

