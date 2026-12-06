FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

COPY ["api-teste.csproj", "./"]
RUN dotnet restore "api-teste.csproj"

COPY . .
RUN dotnet publish "api-teste.csproj" -c Release -o /app/publish /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final
WORKDIR /app
COPY --from=build /app/publish .
ENV ASPNETCORE_HTTP_PORTS=8082
EXPOSE 8082
ENTRYPOINT ["dotnet", "api-teste.dll"]
