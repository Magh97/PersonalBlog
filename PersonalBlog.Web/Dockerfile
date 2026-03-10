# Multi-stage build for ASP.NET Core Razor Pages app
FROM mcr.microsoft.com/dotnet/sdk:10.0-preview AS build
WORKDIR /src

# Copy project files and restore dependencies first for better layer caching
COPY ["PersonalBlog.Web/PersonalBlog.Web.csproj", "PersonalBlog.Web/"]
COPY ["PersonalBlog.Application/PersonalBlog.Application.csproj", "PersonalBlog.Application/"]
COPY ["PersonalBlog.Infrastructure/PersonalBlog.Infrastructure.csproj", "PersonalBlog.Infrastructure/"]
COPY ["PersonalBlog.Domain/PersonalBlog.Domain.csproj", "PersonalBlog.Domain/"]
RUN dotnet restore "PersonalBlog.Web/PersonalBlog.Web.csproj"

# Copy everything else and publish
COPY . .
WORKDIR /src/PersonalBlog.Web
RUN dotnet publish "PersonalBlog.Web.csproj" -c Release -o /app/publish /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:10.0-preview AS final
WORKDIR /app
COPY --from=build /app/publish .

# Expose app port and configure Kestrel binding inside container
EXPOSE 8080
ENV ASPNETCORE_URLS=http://+:8080

ENTRYPOINT ["dotnet", "PersonalBlog.Web.dll"]
