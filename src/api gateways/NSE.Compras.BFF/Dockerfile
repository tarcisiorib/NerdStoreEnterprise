
FROM mcr.microsoft.com/dotnet/aspnet:3.1 AS base
WORKDIR /app
EXPOSE 80
EXPOSE 443

FROM mcr.microsoft.com/dotnet/sdk:3.1 AS build
WORKDIR /src
COPY ["./api gateways/NSE.Compras.BFF/NSE.Compras.BFF.csproj", "api gateways/NSE.Compras.BFF/"]
COPY ["./building blocks/NSE.Core/NSE.Core.csproj", "building blocks/NSE.WebAPI.Core/"]
COPY ["./building blocks/NSE.WebAPI.Core/NSE.WebAPI.Core.csproj", "building blocks/NSE.WebAPI.Core/"]
COPY ["./building blocks/NSE.MessageBus/NSE.MessageBus.csproj", "building blocks/NSE.MessageBus/"]
RUN dotnet restore "api gateways/NSE.Compras.BFF/NSE.Compras.BFF.csproj"
COPY . .
WORKDIR "api gateways/NSE.Compras.BFF"
RUN dotnet build "NSE.Compras.BFF.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "NSE.Compras.BFF.csproj" -c Release -o /app/publish

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "NSE.Compras.BFF.dll"]