
# 1. Aşama: Projeyi derleme
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build

WORKDIR /src

COPY ["HotelManagement.API.csproj", "./"]

RUN dotnet restore "HotelManagement.API.csproj"

COPY . .

RUN dotnet publish "HotelManagement.API.csproj" -c Release -o /app/publish /p:UseAppHost=false

# 2. Aşama: Uygulamayı çalıştırma
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final

RUN apt-get update && apt-get install -y libgssapi-krb5-2 && rm -rf /var/lib/apt/lists/*

WORKDIR /app

COPY --from=build /app/publish .

ENV ASPNETCORE_URLS=http://+:8080

EXPOSE 8080

ENTRYPOINT ["dotnet", "HotelManagement.API.dll"]
