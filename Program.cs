using System.Text.Json;
using System.Text.Json.Nodes;
using Microsoft.EntityFrameworkCore;
using LADOapi;
using LADOapi.Models;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddDbContext<DirectoryDb>(opt => opt.UseInMemoryDatabase("DirectoryDb"));
builder.Services.AddDatabaseDeveloperPageExceptionFilter();

var app = builder.Build();

app.MapGet("/main", async (DirectoryDb db) => await db.Directories.ToListAsync());

app.MapGet("/main/sub", (string path) =>
{
    var directoryInfo = new DirectoryInfo(path);
    var subDirectories = directoryInfo.EnumerateDirectories().Select(subDir => new DirectoryModel
    {
        Name = Path.GetFileName(subDir.FullName),
        Path = subDir.FullName,
        Status = Status.Active,
        CreatedBy = Environment.UserName,
        CreationDate = subDir.CreationTime,
        ModifiedBy = Environment.UserName,
        LastModifiedDate = subDir.LastWriteTime,
        Type = FileType.Directory,
        Size = new byte[0],
        hasParent = true,
        ParentDirectoryId = null // This would be set when saving to the database
    }).ToList();

    return Results.Ok(subDirectories);
});

app.MapPost("/main", async (DirectoryModel directory, DirectoryDb db) =>
{
    // Here you would typically save the directory to the database
    db.Directories.Add(directory);
    await db.SaveChangesAsync();
    // For this example, we'll just return the received directory model
    return Results.Ok(directory);
});

app.Run();
