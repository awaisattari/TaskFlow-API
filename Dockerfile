FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
WORKDIR /src

COPY TaskFlow.sln ./
COPY src/TaskFlow.Domain/*.csproj src/TaskFlow.Domain/
COPY src/TaskFlow.Application/*.csproj src/TaskFlow.Application/
COPY src/TaskFlow.Infrastructure/*.csproj src/TaskFlow.Infrastructure/
COPY src/TaskFlow.Api/*.csproj src/TaskFlow.Api/
COPY tests/TaskFlow.Application.Tests/*.csproj tests/TaskFlow.Application.Tests/

RUN dotnet restore TaskFlow.sln

COPY . .
RUN dotnet publish src/TaskFlow.Api/TaskFlow.Api.csproj -c Release -o /app/publish /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS runtime
WORKDIR /app
COPY --from=build /app/publish .

ENV ASPNETCORE_URLS=http://+:8080
EXPOSE 8080

ENTRYPOINT ["dotnet", "TaskFlow.Api.dll"]
