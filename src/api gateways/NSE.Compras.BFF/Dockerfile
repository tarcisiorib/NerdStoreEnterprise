#See https://aka.ms/containerfastmode to understand how Visual Studio uses this Dockerfile to build your images for faster debugging.

FROM mcr.microsoft.com/dotnet/aspnet:3.1 AS base
WORKDIR /app
EXPOSE 80
EXPOSE 443

FROM mcr.microsoft.com/dotnet/sdk:3.1 AS build
WORKDIR /src
COPY ["src/api gateways/NSE.Compras.BFF/NSE.Compras.BFF.csproj", "src/api gateways/NSE.Compras.BFF/"]
RUN dotnet restore "src/api gateways/NSE.Compras.BFF/NSE.Compras.BFF.csproj"
COPY . .
WORKDIR "/src/src/api gateways/NSE.Compras.BFF"
RUN dotnet build "NSE.Compras.BFF.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "NSE.Compras.BFF.csproj" -c Release -o /app/publish

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "NSE.Compras.BFF.dll"]