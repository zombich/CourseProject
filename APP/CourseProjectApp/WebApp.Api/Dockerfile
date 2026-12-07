FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

COPY ["WebApp.Api/WebApp.Api.csproj", "WebApp.Api/"]
COPY ["WebApp.DatabaseLibrary/WebApp.DatabaseLibrary.csproj", "WebApp.DatabaseLibrary/"]
RUN dotnet restore "WebApp.Api/WebApp.Api.csproj"

COPY . .
WORKDIR "/src/WebApp.Api"
RUN dotnet publish "WebApp.Api.csproj" -c Release -o /app/publish /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final
WORKDIR /app
EXPOSE 8080
ENV ASPNETCORE_URLS=http://+:8080
COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "WebApp.Api.dll"]
