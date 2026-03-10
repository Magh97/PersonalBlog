using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorPages();

// Conditionally register database provider (allows tests to override)
if (builder.Environment.EnvironmentName != "Testing")
{
    builder.Services.AddDbContext<PersonalBlog.Infrastructure.AppDbContext>(
        opt => opt.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection"))
    );
}

builder.Services.AddScoped<PersonalBlog.Domain.Interfaces.Repositories.IPostRepository, PersonalBlog.Infrastructure.Repositories.PostRepository>();
builder.Services.AddScoped<PersonalBlog.Domain.Interfaces.Repositories.ICommentRepository, PersonalBlog.Infrastructure.Repositories.CommentRepository>();

builder.Services.AddScoped<PersonalBlog.Application.Interfaces.Services.IPostService, PersonalBlog.Application.Services.PostService>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();

app.UseRouting();

app.UseAuthorization();

app.MapStaticAssets();
app.MapRazorPages()
   .WithStaticAssets();

app.Run();

// Make the implicit Program class public for integration tests
public partial class Program { }
