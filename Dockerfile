# Build
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src
COPY src/TaskFlow.Data/*.csproj TaskFlow.Data/
COPY src/TaskFlow.Web/*.csproj TaskFlow.Web/
RUN dotnet restore TaskFlow.Web/TaskFlow.Web.csproj
COPY src/TaskFlow.Data/ TaskFlow.Data/
COPY src/TaskFlow.Web/ TaskFlow.Web/
RUN dotnet publish TaskFlow.Web/TaskFlow.Web.csproj -c Release -o /app/publish

# Runtime
FROM mcr.microsoft.com/dotnet/aspnet:8.0
WORKDIR /app
COPY --from=build /app/publish .
EXPOSE 8080
ENV ASPNETCORE_URLS=http://+:8080
ENTRYPOINT ["dotnet", "TaskFlow.Web.dll"]