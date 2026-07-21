FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src
COPY . .
RUN dotnet publish -c Release -o /app

FROM mcr.microsoft.com/dotnet/aspnet:8.0
WORKDIR /app

# Run as non-root
RUN adduser --disabled-password --gecos "" appuser
USER appuser

COPY --from=build /app .
EXPOSE 8080
ENTRYPOINT ["dotnet", "VoteApp.dll"]
