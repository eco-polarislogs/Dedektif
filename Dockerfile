# Dedektif web sürümü: tek konteyner, kurulum gerektirmeyen SQLite.
# Derle:  docker build -t dedektif .
# Çalıştır: docker run -p 8080:8080 -e PORT=8080 dedektif   (isteğe bağlı: -e GEMINI_API_KEY=...)
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src
COPY DedektiflikRPG.csproj ./
RUN dotnet restore DedektiflikRPG.csproj
COPY . .
RUN dotnet publish DedektiflikRPG.csproj -c Release -o /app --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:10.0
WORKDIR /app
COPY --from=build /app ./
RUN mkdir -p /app/Data && rm -f /app/appsettings.json
ENV PORT=8080 \
    DEDEKTIF_PUBLIC=1 \
    DEDEKTIF_DB_PROVIDER=SQLite \
    DEDEKTIF_SQLITE_CONNECTION="Data Source=/app/Data/dedektiflik.db"
EXPOSE 8080
ENTRYPOINT ["dotnet", "DedektiflikRPG.dll"]
